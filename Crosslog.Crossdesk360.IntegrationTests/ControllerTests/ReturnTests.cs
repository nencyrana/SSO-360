using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Command;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Query;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.IntegrationTests.WebApplicationFactory;
using Crosslog.Crossdesk360.Tests;
using FluentAssertions;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.IntegrationTests.ControllerTests
{
    public class ReturnTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory<Program> _factory;

        public ReturnTests(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory;

            // Setup the HttpClient and mock services
            _client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    // Mock the ReturnService
                    var mockReturnService = new Mock<IReturnService>();
                    mockReturnService.Setup(service => service.GetOrderReturnAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(GetMockOrderReturnResult());
                    mockReturnService.Setup(service => service.UpdateOrderReturnAsync(It.IsAny<UpdateOrderReturnCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(true);
                    mockReturnService.Setup(service => service.GenerateCustomerReturnAsync(It.IsAny<GenerateCustomerReturnCommand>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(Result.Success("RET_ORD123"));
                    mockReturnService.Setup(service => service.ValidateOrderReturnAsync(It.IsAny<ValidateOrderReturnCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(Result.Success(true));
                    mockReturnService.Setup(service =>
                       service.CreateEnsembleAsync(It.IsAny<CreateEnsembleCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync("GRP_001");
                    mockReturnService.Setup(service => service.DecreaseQuantityAsync(It.IsAny<DecreaseQuantityCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(true);
                    mockReturnService.Setup(service =>
                        service.ValidateRetourAsync(It.IsAny<ValidateRetourCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(Result.Success());


                    services.AddScoped(_ => mockReturnService.Object);
                });
            }).CreateClient();
        }

        // Mock Order Return Response
        private Result GetMockOrderReturnResult()
        {
            return Result.Success(new OrderReturnEntity
            {
                ReturnNumber = "RET123",
                OrderNumber = "ORD123",
                CustomerId = 1,
                Lines = new List<OrderReturnEntity.LineEntity>
                {
                    new OrderReturnEntity.LineEntity
                    {
                        OrderReturnRetailId = 1,
                        Code = "Product001",
                        Label = "Sample Product",
                        InitialQuantity = 5,
                        CurrentQuantity = 5
                    }
                },
                Events = new List<OrderReturnEntity.EventEntity>
                {
                    new OrderReturnEntity.EventEntity
                    {
                        Date = DateTime.UtcNow,
                        Login = "testuser",
                        State = "Returned"
                    }
                }
            });
        }
        
        [Fact]
        public async Task GetOrderReturn_ReturnsSuccess_WhenReturnExists()
        {
            // Arrange
            var query = new GetOrderReturnQuery { ReturnNumber = "RET123" };

            // Act
            var response = await _client.GetAsync($"/api/return/get-order-return?returnNumber={query.ReturnNumber}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseString = await response.Content.ReadAsStringAsync();
            responseString.Should().Contain("RET123");
            responseString.Should().Contain("ORD123");
            responseString.Should().Contain("Sample Product");
        }

        [Fact]
        public async Task UpdateOrderReturn_ReturnsSuccess_WhenOrderReturnUpdatedSuccessfully()
        {
            // Arrange
            var command = new UpdateOrderReturnCommand
            {
                OrderReturnId = 1, 
                MotiveCode = "Damaged",
                Comment = "Item returned due to damage."
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/return/update-order-return", command);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseString = await response.Content.ReadAsStringAsync();
            responseString.Should().Contain("true");
        }
        [Fact]
        public async Task GenerateCustomerReturn_ReturnsSuccess_WhenReturnGeneratedSuccessfully()
        {
            // Arrange
            var command = new GenerateCustomerReturnCommand
            {
                OrderNumber = "ORD123",
                OrderReturnRequired = true
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/return/generate-customer-return", command);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseString = await response.Content.ReadAsStringAsync();
            responseString.Should().Contain("RET_ORD123");
        }
        [Fact]
        public async Task DecreaseQuantity_ReturnsSuccess_WhenQuantityIsDecreasedSuccessfully()
        {
            // Arrange
            var command = new DecreaseQuantityCommand
            {
                OrderReturnId = 1,
                OrderNumber = "ORD123",
                DecreaseQuantityEntity = new DecreaseQuantityEntity
                {
                    GroupNumber = "GRP001",
                    DecreasedQty = 1,
                    Line = new OrderReturnEntity.LineEntity
                    {
                        OrderReturnRetailId = 101,
                        Code = "PROD123",
                        Label = "Sample Product",
                        InitialQuantity = 5,
                        CurrentQuantity = 4,
                        QualityCode = "Good",
                        BarCode = "1234567890123",
                        ExternalCode = "EXT-PROD123",
                        QualityLabel = "Good Quality",
                        BtnDecreaseQty = "true",
                        BarCodeInternal = "INT-123456",
                        LineInformationTable = "Table1",
                        LineInformations = new List<OrderReturnEntity.LineEntity.LineInformationEntity>
                {
                    new OrderReturnEntity.LineEntity.LineInformationEntity
                    {
                        QualityCode = "QC123",
                        QualityLabel = "High Quality",
                        Comment = "Returned with slight damage",
                        LotCode = "LOT20240421",
                        ExpiredDate = "2025-12-31",
                        NewInformation = true
                    }
                }
                    }
                }
            };
            // Act
            var response = await _client.PostAsJsonAsync("/api/return/decrease-quantity", command);
            var responseString = await response.Content.ReadAsStringAsync();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            responseString.Should().Contain("true");
            
            
        }



        [Fact]
        public async Task ValidateOrderReturn_ReturnsSuccess_WhenValidDataIsProvided()
        {
            // Arrange
            var command = new ValidateOrderReturnCommand
            {
                OrderReturnId = 1,
                OrderNumber = "ORD123",
                ProductCode = "Product001",
                QualityCode = "Good",
                Comment = "Valid return",
                Quantity = 1,
                GroupNumber = "Group1",
                CustomerName = "Test Customer",
                ReturnNumber = "RET123",
                State = 10,
                MotiveCode = "Damage",
                PrinterName = "Printer1",
                Etiquette = "12345"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/return/validate-order-return", command);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseString = await response.Content.ReadAsStringAsync();
            responseString.Should().Contain("true");
        }
        [Fact]
        public async Task CreateEnsemble_ReturnsSuccess_WhenEnsembleIsCreated()
        {
            // Arrange
            var command = new CreateEnsembleCommand
            {
                ProductCode = "PROD123",
                ReturnNumber = "RET123",
                PrinterName = "ZebraPrinter"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/return/create-ensemble", command);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseString = await response.Content.ReadAsStringAsync();
            responseString.Should().Contain("GRP_001");
        }
        [Fact]
        public async Task ValidateRetour_ReturnsSuccess_WhenRetourIsValid()
        {
            // Arrange
            var command = new ValidateRetourCommand
            {
                Login = "Doux Me",
                OrderReturnEntity = new OrderReturnEntity
                {
                    ReturnNumber = "RET_001",
                    OrderReturnId = 1,
                    OrderNumber = "ORD123",
                    CustomerId = 1001,
                    MotiveCode = "Damage",
                    MotiveLabel = "Damaged on Delivery",
                    Comment = "Retour after product damage",
                    CustomerName = "John Doe",
                    CustomerEmail = "john.doe@example.com",
                    CustomerTrigram = "JD",
                    SaleCode = "SC123",
                    StateLabel = "Returned",
                    Events = new List<OrderReturnEntity.EventEntity>
                    {
                        new OrderReturnEntity.EventEntity
                        {
                            ReturnNumber = "RET_ORD123",
                            Date = DateTime.UtcNow,
                            Login = "john.doe",
                            State = "Returned"
                        }
                    },
                    PackReturns = new List<OrderReturnEntity.PackReturnEntity>
                    {
                        new OrderReturnEntity.PackReturnEntity
                        {
                            TrackingNumber = "TRACK123456",
                            CarrierCode = "UPS"
                        }
                    }.ToArray(),


                    Lines = new List<OrderReturnEntity.LineEntity>
                    {
                        new OrderReturnEntity.LineEntity
                        {
                            OrderReturnRetailId = 10,
                            Code = "PROD123",
                            Label = "Test Product",
                            InitialQuantity = 2,
                            CurrentQuantity = 1,
                            QualityCode = "Good",
                            BarCode = "BAR123",
                            ExternalCode = "EXT123",
                            QualityLabel = "Good Quality",
                            BtnDecreaseQty = "ture",
                            BarCodeInternal = "INTBAR123",
                            LineInformationTable = "Table-01",
                            LineInformations = new List<OrderReturnEntity.LineEntity.LineInformationEntity>
                            {
                                new OrderReturnEntity.LineEntity.LineInformationEntity
                                {
                                    QualityCode = "Q01",
                                    QualityLabel = "Quality A",
                                    Comment = "Looks okay",
                                    LotCode = "LOT001",
                                    ExpiredDate = "2025-12-31",
                                    NewInformation = true
                                }
                            }
                        }
                    }
                }
            };

            try
            {
                // Act
                var response = await _client.PostAsJsonAsync("/api/return/validate-retour", command);
                var responseString = await response.Content.ReadAsStringAsync();

                // Debug Output
                Console.WriteLine("Status Code: " + response.StatusCode);
                Console.WriteLine("Response Body: " + responseString);

                // Assert
                response.StatusCode.Should().Be(HttpStatusCode.OK);
                responseString.Should().Contain("true"); // Adjust based on actual API response
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception occurred: " + ex.Message);
                Console.WriteLine("Stack Trace: " + ex.StackTrace);
                throw;
            }
        }


    }
}
