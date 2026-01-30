using Crosslog.Crossdesk360.Infrastructure.DataContext;
using Crosslog.Crossdesk360.IntegrationTests.WebApplicationFactory;
using FluentAssertions;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.TestHost;
using Crosslog.Crossdesk360.Application.Abstractions;
using Moq;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using System.Text.Json;

namespace Crosslog.Crossdesk360.IntegrationTests.ControllerTests
{
    public class OrderTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory<Program> _factory;

        public OrderTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    // Remove real IOrderService
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IOrderService));
                    if (descriptor != null) services.Remove(descriptor);

                    // Add mocked IOrderService
                    var mockOrderService = new Mock<IOrderService>();
                    mockOrderService
                        .Setup(service => service.GetCustomerOrderAsync(It.IsAny<GetByOrderNumberQuery>(), false, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(Result.Success(new CustomerOrderResult
                        {
                            OrderId = 1,
                            OrderNumber = "ORD-123",
                            CustomerId = 1,
                            CarrierCode = "UPS",
                            DeliveryAddress = new(),
                            BillingAttribute = new(),
                        }));
                    mockOrderService.Setup(service =>
                       service.GetOrders(It.IsAny<GetOrdersQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(GetMockOrders());

                    services.AddSingleton(mockOrderService.Object);
                });
            }).CreateClient();
        }
        private List<GetOrdersResult> GetMockOrders()
        {
            return new List<GetOrdersResult>
            {
                new GetOrdersResult
                {
                    OrderNumber = "ORD_001",
                    CarrierCode = "UPS",
                    CarrierName = "UPS",
                    OrderDate = DateTime.UtcNow,
                    StateCode = "101",
                    OrderState = "Shipped"
                }
            };
        }
        [Fact]
        public async Task GetOrders_ReturnsSuccessAndData()
        {
            // Arrange
            var query = new GetOrdersQuery
            {
                OrderNumber = "ORD_001",
                CustomerName = "TestCustomer",
                Limit = 10,
                Origine = 0,               
                AuthenticationUserId = 1,  
                Login = "testuser",         
                Blocked = "no",            
                Company = "TestCompany",    
                Facture = "TestFacture",    
                ZipCode = "12345",           
                BrandCode = "Brand123",      
                OrderState = "Shipped",      
                PackNumber = "1",             
                CarrierCode = "UPS",       
                CountryCode = "US",          
                ProductCode = "Product123",  
                OrderNumberMother = "ORD-M1", 
                HouseAirWaybillCode = "HAWB123"
            };

            var content = new StringContent(
                Newtonsoft.Json.JsonConvert.SerializeObject(query),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _client.PostAsync("/api/order/get-orders", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);  
        }

        [Fact]
        public async Task GetCustomerOrder_ReturnsOrder_WhenOrderExists()
        {
            // Act
            var response = await _client.GetAsync("/api/order/get-customer-order?OrderNumber=ORD-123");

            // Assert
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();

            responseString.Should().Contain("ORD-123");
        }

    }
}
