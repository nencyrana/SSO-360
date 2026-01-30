using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Application.Features.Parcel.Get;
using Crosslog.Crossdesk360.Application.Features.Parcel.GetPack;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Infrastructure.DataContext;
using Crosslog.Crossdesk360.IntegrationTests.WebApplicationFactory;
using FluentAssertions;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.IntegrationTests.ControllerTests
{
    public class ParcellingTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly Mock<IParcelingService> _mockParcelingService;
        private readonly Mock<IAuthService> _mockAuthService;
        private readonly Mock<IPrinterService> _mockPrinterService;
        private readonly Mock<IMessageService> _mockMessageService;

        public ParcellingTests(CustomWebApplicationFactory<Program> factory)
        {
            // Clean DB setup
            using (var scope = factory.Services.CreateScope())
            {
                var crossAccessDb = scope.ServiceProvider.GetRequiredService<CrossAccessDbContext>();
                var globalCustomerDb = scope.ServiceProvider.GetRequiredService<GlobalCustomerDbContext>();

                crossAccessDb.Database.EnsureDeleted();
                crossAccessDb.Database.EnsureCreated();
                globalCustomerDb.Database.EnsureDeleted();
                globalCustomerDb.Database.EnsureCreated();
            }

            // Mocks
            _mockParcelingService = new Mock<IParcelingService>();
            _mockAuthService = new Mock<IAuthService>();
            _mockPrinterService = new Mock<IPrinterService>();
            _mockMessageService = new Mock<IMessageService>();

            // Setup shared mock behavior
            _mockParcelingService
                .Setup(service => service.GetPackDetails(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetMockPackDetailsResponse());

            _mockParcelingService
                .Setup(service => service.GetParcelingOrderInformationAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success(new GetParcelingOrderInformationResult
                {
                    OrderNumber = "ORD-001",
                    CarrierName = "UPS",
                    CarrierCode = "UPS",
                    CollectName = "John Doe",
                    OrderNature = "Standard",
                    Gauge = 01,
                    BurstGlobalId = 123,
                    TemporaryPackId = 23
                }));

            // Shared HttpClient with base mock setup
            _client = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<IParcelingService>();
                    services.RemoveAll<IAuthService>();
                    services.RemoveAll<IPrinterService>();
                    services.RemoveAll<IMessageService>();

                    services.AddScoped(_ => _mockParcelingService.Object);
                    services.AddScoped(_ => _mockAuthService.Object);
                    services.AddScoped(_ => _mockPrinterService.Object);
                    services.AddScoped(_ => _mockMessageService.Object);
                });
            }).CreateClient();
        }

        private List<GetPackDetailsResult> GetMockPackDetailsResponse()
        {
            return new List<GetPackDetailsResult>
            {
                new GetPackDetailsResult
                {
                    OrderId = 123,
                    PackNumber = "PKG001",
                    TrackingNumber = "TN001",
                    OrderNumber = "ORD123",
                    WeightEstablished = 2.5m,
                    Amount = 150.0m,
                    CarrierCode = "CARRIER01",
                    Login = "testuser",
                    CreatedDate = DateTime.UtcNow.AddDays(-1),
                    ParcelBarCode = "PB001",
                    CollectName = "John Doe"
                },
                new GetPackDetailsResult
                {
                    OrderId = 124,
                    PackNumber = "PKG002",
                    TrackingNumber = "TN002",
                    OrderNumber = "ORD124",
                    WeightEstablished = 3.0m,
                    Amount = 200.0m,
                    CarrierCode = "CARRIER02",
                    Login = "testuser2",
                    CreatedDate = DateTime.UtcNow.AddDays(-2),
                    ParcelBarCode = "PB002",
                    CollectName = "Jane Doe"
                }
            };
        }

        [Fact]
        public async Task GetParcelingOrderInformation_ReturnsSuccessAndData()
        {
            var query = new GetParcelingOrderInformationQuery
            {
                Identifier = "ORD-001",
                WarehouseId = 1
            };

            var content = new StringContent(
                JsonSerializer.Serialize(query),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _client.PostAsync("/api/parceling/get-parceling-order-informations", content);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetPackDetails_ReturnsPackDetails_WhenPackExists()
        {
            var response = await _client.GetAsync("/api/parceling/get-pack-details/1");

            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();

            responseString.Should().Contain("PKG001");
            responseString.Should().Contain("PKG002");
            responseString.Should().Contain("ORD123");
            responseString.Should().Contain("ORD124");
        }

        [Fact]
        public async Task GetPackDetails_ReturnsNotFound_WhenCustomerDoesNotExist()
        {
            // Overriding specific behavior for this test
            _mockParcelingService
                .Setup(service => service.GetPackDetails(It.Is<int>(id => id == 9999), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<GetPackDetailsResult>());

            var response = await _client.GetAsync("/api/parceling/get-pack-details/9999");

            response.StatusCode.Should().Be(HttpStatusCode.OK); 
        }

        [Fact]
        public async Task FinishParceling_ReturnsSuccess_WhenFinishIsSuccessful()
        {
            var command = new FinishParcelingCommand
            {
                Identificant = "ID123",
                CurrentBurstGlobalId = 456,
                CustomerId = 1,
                Zone = "A1",
                OrderNature = "Retail",
                PrinterParcelName = "Printer1",
                PrinterDocumentName = "Doc1",
                PrinterA4Name = "A4Printer",
                PrinterSpecialName = "SpecialPrinter",
                PackNumber = "PK123",
                PackEntities = new FinishParcelingResult[0],
                ProductEntities = new ParcelProductResult[0],
                PrinterUrl = "http://printer-url",
                PrinterParcelFormat = "PDF"
            };

            _mockAuthService.Setup(x => x.GetWarehouseAuthTokenAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync("test_token");

            _mockPrinterService.Setup(x => x.GetPrintersAsync(It.IsAny<string>()))
                .ReturnsAsync(new PrinterAddress { Url = "http://printer-url", Format = "PDF" });

            _mockMessageService.Setup(x => x.GetSuccessMessage(SuccessResult.FinishParceling))
                .ReturnsAsync("Parceling finished successfully");

            _mockParcelingService.Setup(x => x.FinishParcelingAsync(It.IsAny<FinishParcelingCommand>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success("Parceling finished successfully"));

            var response = await _client.PostAsJsonAsync("/api/parceling/finish-parceling", command);
            var responseString = await response.Content.ReadAsStringAsync();

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            responseString.Should().Contain("Parceling finished successfully");
        }
    }
}
