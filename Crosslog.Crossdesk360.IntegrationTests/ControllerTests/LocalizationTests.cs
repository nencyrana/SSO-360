using Crosslog.Crossdesk360.IntegrationTests.WebApplicationFactory;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;
using Crosslog.Crossdesk360.Application.Features.Localization.Get;
using MySqlX.XDevAPI;
using System.Net.Http.Headers;
using Crosslog.Crossdesk360.Domain.Shared;
using Newtonsoft.Json.Linq;
using Crosslog.Crossdesk360.Application.Features.Localization.Add;
using Crosslog.Crossdesk360.Tests;
using Crosslog.Crossdesk360.Infrastructure.DataContext;
using Microsoft.Extensions.DependencyInjection;
using Crosslog.Crossdesk360.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Moq;
using Crosslog.Crossdesk360.Application.Features.Localization.Update;

namespace Crosslog.Crossdesk360.IntegrationTests.ControllerTests
{
    public class LocalizationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory<Program> _factory;
        private readonly IServiceScope _scope;


        public LocalizationTests(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
            _scope = _factory.Services.CreateScope();

            // Clear existing data and reseed
            var crossAccessDb = _scope.ServiceProvider.GetRequiredService<CrossAccessDbContext>();
            var globalCustomerDb = _scope.ServiceProvider.GetRequiredService<GlobalCustomerDbContext>();

            // Clear existing data
            crossAccessDb.Database.EnsureDeleted();
            crossAccessDb.Database.EnsureCreated();
            globalCustomerDb.Database.EnsureDeleted();
            globalCustomerDb.Database.EnsureCreated();

            // Seed fresh data
            DatabaseSeedHelper.SeedCrossAccessData(crossAccessDb);
            DatabaseSeedHelper.SeedGlobalCustomerData(globalCustomerDb);
        }
        [Fact]
        public async Task GetAllLocalizations_ReturnsSuccessAndData()
        {
            // Act
            var response = await _client.GetAsync("/api/localization/get-all");

            // Assert status code
            response.StatusCode.Should().Be(HttpStatusCode.OK, "success");

            // Parse content
            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);

            // Assert top-level success
            json["isSuccess"]?.Value<bool>().Should().BeTrue("success");

        }
        [Fact]
        public async Task GetAllLocalizations_EachItem_ShouldContainRequiredFields()
        {
            var response = await _client.GetAsync("/api/localization/get-all");
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);

            var data = json["data"] as JArray;
            data.Should().NotBeNull();

            foreach (var item in data)
            {
                item["localizationLabelId"]?.Type.Should().Be(JTokenType.Integer);
                item["code"]?.Value<string>().Should().NotBeNullOrWhiteSpace();
                item["applicationId"]?.Type.Should().Be(JTokenType.Integer);
                item["applicationName"]?.Value<string>().Should().NotBeNullOrWhiteSpace();

                var localizationArray = item["localization"] as JArray;
                localizationArray.Should().NotBeNull().And.HaveCountGreaterThan(0);

                foreach (var loc in localizationArray)
                {
                    loc["languageId"]?.Type.Should().Be(JTokenType.Integer);
                    loc["languageName"]?.Value<string>().Should().NotBeNullOrWhiteSpace();
                    loc["text"]?.Value<string>().Should().NotBeNullOrWhiteSpace();
                    loc["languageCode"]?.Value<string>().Should().NotBeNullOrWhiteSpace();
                }
            }
        }

        [Fact]
        public async Task AddLocalization_ReturnsSuccess_WhenValidRequest()
        {
            // Arrange
            TestHttpContextHelper.SetUserId(255);

            var command = new AddLocalizationCommand
            {
                Code = "TEST_CODE",
                ApplicationId = 1, // Matches seeded application
                ApplicationName = "TestApp",
                Translations = new List<LocalizationInput>
            {
                new LocalizationInput
                {
                    LanguageId = 1, // Matches seeded language
                    Text = "Test text"
                }
            }
            };

            var content = new StringContent(JsonConvert.SerializeObject(command),
                Encoding.UTF8, "application/json");

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", "test-token");

            // Act
            var response = await _client.PostAsync("/api/localization/add-localization", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var json = JObject.Parse(responseBody);
            json["isSuccess"].Value<bool>().Should().BeTrue();
            json["data"].Value<int>().Should().BeGreaterThan(0);
        }
        [Fact]
        public async Task GetLocalizationById_ReturnsSuccess_WhenValidId()
        {
            // Arrange
            var localizationId = 1; 

            // Act
            var response = await _client.GetAsync($"/api/localization/{localizationId}");
            var responseBody = await response.Content.ReadAsStringAsync();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var json = JObject.Parse(responseBody);
            json["isSuccess"].Value<bool>().Should().BeTrue();

            var data = json["data"];
            data.Should().NotBeNull();
            data["localizationLabelId"].Value<int>().Should().Be(localizationId);
            data["code"].Value<string>().Should().Be("TEST_LABEL");
            data["applicationId"].Value<int>().Should().Be(1);

            var localizations = data["localization"] as JArray;
            localizations.Should().NotBeNull().And.HaveCount(1);
            localizations[0]["languageId"].Value<int>().Should().Be(1);
            localizations[0]["text"].Value<string>().Should().Be("Test text");
        }

        [Fact]
        public async Task GetLocalizationById_ReturnsCompleteData_WhenMultipleTranslationsExist()
        {
            // Arrange 
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CrossAccessDbContext>();

            var label = await db.LocalizationLabels
                .Include(x => x.Localization)
                .FirstOrDefaultAsync(x => x.LocalizationLabelId == 1);

            label.Localization.Add(new Localization
            {
                LanguageId = 2, // Assuming you have language with ID 2 seede
                Text = "Test text in French",
                CreatedAt = DateTime.Now,
                CreatedBy = 123
            });

            await db.SaveChangesAsync();

            // Act
            var response = await _client.GetAsync("/api/localization/1");
            var responseBody = await response.Content.ReadAsStringAsync();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var json = JObject.Parse(responseBody);
            var localizations = json["data"]["localization"] as JArray;
            localizations.Should().NotBeNull().And.HaveCount(2);
        }
        [Fact]
        public async Task GetLocalizationById_ReturnsEmptyLocalizations_WhenNoTranslationsExist()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CrossAccessDbContext>();

            var label = new LocalizationLabel
            {
                LocalizationLabelId = 2,
                Code = "EMPTY_LABEL",
                ApplicationId = 1,
                CreatedAt = DateTime.Now,
                CreatedBy = 123,
                Localization = new List<Localization>()
            };
            db.LocalizationLabels.Add(label);
            await db.SaveChangesAsync();

            // Act
            var response = await _client.GetAsync("/api/localization/2");
            var responseBody = await response.Content.ReadAsStringAsync();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var json = JObject.Parse(responseBody);
            var localizations = json["data"]["localization"] as JArray;
            localizations.Should().NotBeNull().And.BeEmpty();
        }
        [Fact]
        public async Task UpdateLocalization_ReturnsSuccess_WhenValidRequest()
        {
            // Arrange
            TestHttpContextHelper.SetUserId(999); 

            var updateCommand = new UpdateLocalizationCommand
            {
                LocalizationLabelId = 1, // Existing label from seed
                Code = "UPDATED_LABEL",
                ApplicationId = 1,
                ApplicationName = "TestApp",
                Translations = new List<LocalizationInput>
                {
                    new LocalizationInput
                    {
                        LanguageId = 1,
                        Text = "Updated test text"
                    },
                    new LocalizationInput
                    {
                        LanguageId = 2,
                        Text = "Nuevo texto"
                    }
                }
            };

            var content = new StringContent(JsonConvert.SerializeObject(updateCommand),
                Encoding.UTF8, "application/json");

            var token = await GetMockAuthTokenAsync(); 
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.PostAsync("/api/localization/update-localization", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var json = JObject.Parse(responseBody);
            json["isSuccess"].Value<bool>().Should().BeTrue();
            json["message"].Value<string>().Should().NotBeNullOrEmpty();
        }
        [Fact]
        public async Task DeleteLocalization_ReturnsSuccess_WhenValidId()
        {
            // Arrange
            const int idToDelete = 100;

            // Act
            var response = await _client.DeleteAsync($"/api/localization/delete-localization/{idToDelete}");
            var responseBody = await response.Content.ReadAsStringAsync();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var json = JObject.Parse(responseBody);
            json["isSuccess"].Value<bool>().Should().BeTrue();
            json["message"].Value<string>().Should().NotBeNullOrEmpty();
        }


        [Fact]
        public async Task DeleteLocalization_ReturnsBadRequest_WhenInvalidInput()
        {
            // Arrange - Invalid ID format
            var invalidId = "abc";

            // Act
            var response = await _client.DeleteAsync($"/api/localization/delete-localization/{invalidId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        private Task<string> GetMockAuthTokenAsync()
        {
            // Return a mock token for testing
            var token = "mock-auth-token";
            return Task.FromResult(token);
        }

    }
}
