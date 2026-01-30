using Crosslog.Crossdesk360.Infrastructure.DataContext;
using Crosslog.Crossdesk360.IntegrationTests.WebApplicationFactory;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.IntegrationTests.ControllerTests
{
    public class MenusTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory<Program> _factory;
        private readonly IServiceScope _scope;

        public MenusTests(CustomWebApplicationFactory<Program> factory)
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
            DatabaseSeedHelper.SeedMenusData(crossAccessDb);
        }

        [Fact]
        public async Task GetMenusByRole_ReturnsSuccessAndData()
        {
            // Arrange
            var token = await GetMockAuthTokenAsync(); 
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/menus/get-by-role");

            // Assert status code
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK, "success");

            // Parse content
            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);

            // Assert top-level success
            json["isSuccess"]?.Value<bool>().Should().BeTrue("success");
        }

       


        [Fact]
        public async Task GetMenusByRole_EachItem_ShouldContainRequiredFields()
        {
            var response = await _client.GetAsync("/api/menus/get-by-role");
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);

            var data = json["data"] as JArray;
            data.Should().NotBeNull();

            foreach (var item in data)
            {
                item["menuId"]?.Type.Should().Be(Newtonsoft.Json.Linq.JTokenType.Integer);
                item["appName"]?.Value<string>().Should().NotBeNullOrWhiteSpace();
                item["appIdentifier"]?.Value<string>().Should().NotBeNullOrWhiteSpace();
                item["path"]?.Value<string>().Should().NotBeNullOrWhiteSpace();
                item["icon"]?.Value<string>().Should().NotBeNullOrWhiteSpace();
                item["order"]?.Type.Should().Be(Newtonsoft.Json.Linq.JTokenType.Integer);
            }
        }

        [Fact]
        public async Task GetMenusByRole_ReturnsError_WhenNoMenusAvailable()
        {
            // Act
            using (var scope = _factory.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<CrossAccessDbContext>();

                // Remove all menus (seeded data) to simulate an empty menu set
                dbContext.Menus.RemoveRange(dbContext.Menus);
                await dbContext.SaveChangesAsync();
            }

            var response = await _client.GetAsync("/api/menus/get-by-role");

            // Assert status code and response
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK, "success");
            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);
            json["data"]?.HasValues.Should().BeFalse("no menus are available");
        }

        [Fact]
        public async Task AddMenu_ReturnsSuccess_WhenDataIsValid()
        {
            // Arrange
            var labelId = await GetAnyLocalizationLabelIdAsync();
            var command = new
            {
                AppId = 1,
                Path = "/new-menu",
                MenuIconId = 1,
                LocalizationLabelId = labelId,
                ParentId = (int?)null
            };

            var content = new StringContent(JsonConvert.SerializeObject(command), Encoding.UTF8, "application/json");
            var token = await GetMockAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.PostAsync("/api/menus/add-menu", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var body = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(body);

            json["isSuccess"]?.Value<bool>().Should().BeTrue("menu added successfully");
            json["data"]?.Value<int>().Should().BeGreaterThan(0, "new menu ID returned");
        }
        [Fact]
        public async Task AddMenu_ReturnsBadRequest_WhenMissingRequiredField()
        {
            var command = new
            {
                // Missing AppId and Path
                MenuIconId = 1,
                LocalizationLabelId = 1
            };

            var content = new StringContent(JsonConvert.SerializeObject(command), Encoding.UTF8, "application/json");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "mock-token");

            var response = await _client.PostAsync("/api/menus/add-menu", content);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, "missing required fields should cause a bad request");
        }
        [Fact]
        public async Task AddMenu_CreatesChildMenu_WhenParentIdIsValid()
        {
            var labelId = await GetAnyLocalizationLabelIdAsync();

            var command = new
            {
                AppId = 1,
                Path = "/parent/settings/advanced",
                MenuIconId = 1,
                LocalizationLabelId = labelId,
                ParentId = 2 // settings menu from seed
            };

            var content = new StringContent(JsonConvert.SerializeObject(command), Encoding.UTF8, "application/json");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "mock-token");

            var response = await _client.PostAsync("/api/menus/add-menu", content);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var json = JObject.Parse(await response.Content.ReadAsStringAsync());

            json["isSuccess"]?.Value<bool>().Should().BeTrue();
            json["data"]?.Value<int>().Should().BeGreaterThan(0, "a child menu ID should be returned");
        }
        [Fact]
        public async Task UpdateMenu_ReturnsSuccess_WhenValid()
        {
            var updateCommand = new
            {
                MenuId = 3, // existing from seeded data
                Path = "/profile-updated",
                ParentId = 2,
                MenuIconId = 2,
                LocalizationLabelId = 1,
                AppId = 1
            };

            var content = new StringContent(JsonConvert.SerializeObject(updateCommand), Encoding.UTF8, "application/json");

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "mock-token");
            var response = await _client.PostAsync("/api/menus/update-menu", content);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var body = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(body);

            json["isSuccess"]?.Value<bool>().Should().BeTrue("the update should be successful");
            json["data"]?.Value<bool>().Should().BeTrue("should return true if update was successful");
        }
        [Fact]
        public async Task GetMenuById_ReturnsSuccess_WhenMenuExists()
        {
            // Arrange
            int existingMenuId = 3; // seeded menu
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "mock-token");

            // Act
            var response = await _client.GetAsync($"/api/menus/get-menu-by-id/{existingMenuId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);

            json["isSuccess"]?.Value<bool>().Should().BeTrue();
            json["data"]?["menuId"]?.Value<int>().Should().Be(existingMenuId);
            json["data"]?["path"]?.Value<string>().Should().NotBeNullOrWhiteSpace();
            json["data"]?["applicationId"]?.Type.Should().Be(JTokenType.Integer);
            json["data"]?["iconId"]?.Type.Should().Be(JTokenType.Integer);
        }
        [Fact]
        public async Task GetMenuById_ReturnsNullData_WhenMenuDoesNotExist()
        {
            // Arrange
            int nonExistentId = 9999;
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "mock-token");

            // Act
            var response = await _client.GetAsync($"/api/menus/get-menu-by-id/{nonExistentId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);

            json["isSuccess"]?.Value<bool>().Should().BeTrue("handler handles not-found gracefully");
            json["data"]?.Type.Should().Be(JTokenType.Null, "data should be null if menu not found");
        }
        [Fact]
        public async Task DeleteMenu_ShouldSucceed_WhenMenuExists()
        {
            // Arrange
            var menuIdToDelete = 4; // seeded menu
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "mock-token");

            // Act
            var response = await _client.DeleteAsync($"/api/menus/delete-menu/{menuIdToDelete}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);

            json["isSuccess"]?.Value<bool>().Should().BeTrue("menu deleted successfully");
            json["data"]?.Value<bool>().Should().BeTrue("return true");
        }
        private async Task<int> GetAnyLocalizationLabelIdAsync()
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CrossAccessDbContext>();
            return await Task.FromResult(db.LocalizationLabels.First().LocalizationLabelId);
        }
        private Task<string> GetMockAuthTokenAsync()
        {
            // Return a mock token for testing
            var token = "mock-auth-token";  
            return Task.FromResult(token);
        }

    }
}
