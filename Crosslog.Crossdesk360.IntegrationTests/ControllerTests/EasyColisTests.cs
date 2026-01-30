using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.EasyColis;
using Crosslog.Crossdesk360.IntegrationTests.WebApplicationFactory;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Moq;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Xunit;

namespace Crosslog.Crossdesk360.IntegrationTests.ControllerTests
{
    public class EasyColisTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory<Program> _factory;

        public EasyColisTests(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory;

            // Setup HttpClient with mocked IEasyColisService
            _client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    var mockEasyColisService = new Mock<IEasyColisService>();
                    mockEasyColisService
                        .Setup(service => service.GetLatestPackForCustomerAsync(It.IsAny<GetLatestPackForCustomerQuery>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(GetMockLatestPackList());

                    services.AddScoped(_ => mockEasyColisService.Object);
                });
            }).CreateClient();
        }

        private List<GetLatestPackForCustomerResult> GetMockLatestPackList()
        {
            return new List<GetLatestPackForCustomerResult>
            {
                new GetLatestPackForCustomerResult
                {
                    OrderId = 101,
                    PackNumber = "PACK_001",
                    TrackingNumber = "TRACK123",
                    OrderNumber = "ORD001",
                    WeightEstablished = 1.5m,
                    Amount = 99.99m,
                    CarrierCode = "UPS",
                    CarrierName = "UPS Express",
                    CreatedDate = DateTime.UtcNow,
                    ParcelBarCode = "BAR123456",
                    CollectName = "CollectPoint A",
                }
            };
        }

        [Fact]
        public async Task GetLatestPackForCustomer_ReturnsSuccessAndData()
        {
            // Arrange
            var token = await GetMockAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/easycolis/get-latest-pack-for-customer");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseString = await response.Content.ReadAsStringAsync();
            var jsonDoc = JsonDocument.Parse(responseString);
            var root = jsonDoc.RootElement;

            root.GetProperty("isSuccess").GetBoolean().Should().BeTrue();
            root.GetProperty("data").ValueKind.Should().Be(JsonValueKind.Array);

            var firstItem = root.GetProperty("data").EnumerateArray().First();
            firstItem.GetProperty("orderId").GetInt32().Should().Be(101);
            firstItem.GetProperty("packNumber").GetString().Should().Be("PACK_001");
        }

        private Task<string> GetMockAuthTokenAsync()
        {
            return Task.FromResult("mock-auth-token");
        }
    }
}
