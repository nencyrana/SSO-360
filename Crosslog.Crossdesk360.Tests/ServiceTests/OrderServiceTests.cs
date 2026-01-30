using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Infrastructure.Services;
using Crosslog.Crossdesk360.Tests;
using FluentAssertions;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MockQueryable;
using MockQueryable.Moq;
using Moq;
using System.Data;
using System.Security.Claims;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class OrderServiceTests
    {
        private readonly Mock<IRepositoryFactory> _mockRepositoryFactory;
        private readonly Mock<IRepository> _mockGlobalRepository;
        private readonly Mock<IRepository> _mockCrossAccessRepository;
        private readonly Mock<IQuickAccessService> _mockQuickAccessService;
        private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private readonly OrderService _orderService;

        public OrderServiceTests()
        {
            _mockRepositoryFactory = new Mock<IRepositoryFactory>();
            _mockGlobalRepository = new Mock<IRepository>();
            _mockCrossAccessRepository = new Mock<IRepository>();
            _mockQuickAccessService = new Mock<IQuickAccessService>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();

            // Setup static customer ID 255
            var claims = new List<Claim> { new Claim("customer_id", "255") };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);
            _mockHttpContextAccessor.Setup(x => x.HttpContext).Returns(new DefaultHttpContext { User = principal });
            ResourceManager.SetHttpContextAccessor(_mockHttpContextAccessor.Object);

            _mockRepositoryFactory.Setup(x => x.GlobalCustomerRepository()).Returns(_mockGlobalRepository.Object);
            _mockRepositoryFactory.Setup(x => x.CrossAccessRepository()).Returns(_mockCrossAccessRepository.Object);

            _orderService = new OrderService(_mockRepositoryFactory.Object, _mockQuickAccessService.Object);
        }

        [Fact]
        public async Task GetOrderRetailAsync_ShouldReturnOrder_WithCorrectCustomerId255()
        {
            // Arrange
            var query = new GetByOrderNumberQuery { OrderNumber = "TEST123" };
            var mockDataReader = new Mock<IDataReader>();
            mockDataReader.SetupSequence(x => x.Read())
                .Returns(true)
                .Returns(false);

            // Setup all IDataReader column values
            mockDataReader.Setup(x => x.GetOrdinal("LockCode")).Returns(1);
            mockDataReader.Setup(x => x.IsDBNull(1)).Returns(false);
            mockDataReader.Setup(x => x.GetString(1)).Returns("123");
            mockDataReader.Setup(x => x.GetOrdinal("CustomerId")).Returns(2);
            mockDataReader.Setup(x => x.GetInt32(2)).Returns(255);



            _mockGlobalRepository.Setup(x => x.ExecuteDataReaderAsync(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<CommandType>()))
                .ReturnsAsync(mockDataReader.Object);

            // Act
            var result = await _orderService.GetOrderRetailAsync(query);

            // Assert
            result.Should().NotBeNull();
            result.CustomerId.Should().Be(255);
        }

        [Fact]
        public async Task GetProductInformationByProductCodesAsync_ShouldReturnProducts_ForCustomer255()
        {
            // Arrange
            var productCodes = new List<string> { "PROD1", "PROD2" };
            var products = new List<Product>
            {
                new Product { ProductId = 1, ProductCode = "PROD1", CustomerId = 255 },
                new Product { ProductId = 2, ProductCode = "PROD2", CustomerId = 255 }
            };

            var mockDbSet = products.AsQueryable().BuildMock();
            _mockGlobalRepository.Setup(x => x.GetQuery<Product>())
                .Returns(mockDbSet);

            // Act
            var result = await _orderService.GetProductInformationByProductCodesAsync(255, productCodes, CancellationToken.None);

            // Assert
            result.Should().HaveCount(2);
            result.Should().OnlyContain(p => p.ProductCode == "PROD1" || p.ProductCode == "PROD2");
        }

        [Fact]
        public async Task GetParameterValueAsync_ShouldReturnParameter_ForCustomer255()
        {
            // Arrange
            var parameter = new CustomerParameterSetting
            {
                CustomerId = 255,
                Value = "1",
                CustomerParameter = new CustomerParameter { Code = "TEST_PARAM" }
            };

            var mockDbSet = new List<CustomerParameterSetting> { parameter }.AsQueryable().BuildMock();
            _mockGlobalRepository.Setup(x => x.GetQuery<CustomerParameterSetting>())
                .Returns(mockDbSet);

            // Act
            var result = await _orderService.GetParameterValueAsync(255, "TEST_PARAM");

            // Assert
            result.Should().Be("1");
        }
    }
}