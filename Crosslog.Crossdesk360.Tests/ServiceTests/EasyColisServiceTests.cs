using Crosslog.Crossdesk360.Application.Features.EasyColis;
using Crosslog.Crossdesk360.Domain.Models;
using Moq;
using FluentAssertions;
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Infrastructure.Services;
using System.Data;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Crosslog.Crossdesk360.Domain.Helpers;
using Microsoft.AspNetCore.Http;

namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class EasyColisServiceTests
    {
        private readonly Mock<IRepositoryFactory> _mockRepositoryFactory;
        private readonly Mock<IRepository> _mockRepository;
        private readonly Mock<IRepository> _mockCrossAccessRepository;
        private readonly EasyColisService _easyColisService;
        private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private readonly Mock<IResourceManager> _mockResourceManager;

        public EasyColisServiceTests()
        {
            _mockRepositoryFactory = new Mock<IRepositoryFactory>();
            _mockRepository = new Mock<IRepository>();
            _mockCrossAccessRepository = new Mock<IRepository>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockResourceManager = new Mock<IResourceManager>();

            _mockRepositoryFactory.Setup(x => x.GlobalCustomerRepository()).Returns(_mockRepository.Object);
            _mockRepositoryFactory.Setup(x => x.CrossAccessRepository()).Returns(_mockCrossAccessRepository.Object);

            _easyColisService = new EasyColisService(_mockRepositoryFactory.Object);
        }
        [Fact]
        public async Task GetLatestPackForCustomerAsync_ShouldReturnLatestPackForCustomer()
        {
            // Arrange
            var query = new GetLatestPackForCustomerQuery
            {
               
            };

            var customerId = 1; 
            _mockResourceManager.Setup(rm => rm.CustomerId).Returns(customerId);

            var mockRoles = new List<AspNetRole>
            {
               new AspNetRole { Name = "Admin" },
               new AspNetRole { Name = "User" }
            };

            // Create a mock DbSet for AspNetRole using BuildMockDbSet() method
            var mockRolesDbSet = mockRoles.AsQueryable().BuildMockDbSet();
            _mockCrossAccessRepository.Setup(x => x.GetQuery<AspNetRole>())
                .Returns(mockRolesDbSet.Object);

            var resultData = new List<GetLatestPackForCustomerResult>
            {
                new GetLatestPackForCustomerResult { CarrierCode = "CARRIER123" },
                new GetLatestPackForCustomerResult { CarrierCode = "CARRIER456" }
            };

            // Mocking the QueryAsync method with the correct parameters
            _mockRepository.Setup(x => x.QueryAsync<GetLatestPackForCustomerResult>(
                    It.IsAny<string>(),  
                    It.IsAny<object>(),  
                    It.IsAny<CommandType>()
                ))
                .ReturnsAsync(resultData);

            // Simulate the HTTP context (mock IHttpContextAccessor)
            var mockHttpContext = new Mock<HttpContext>();
            var mockRequest = new Mock<HttpRequest>();
            mockRequest.Setup(req => req.Headers["Customerid"]).Returns("1");
            mockHttpContext.Setup(ctx => ctx.Request).Returns(mockRequest.Object);
            _mockHttpContextAccessor.Setup(h => h.HttpContext).Returns(mockHttpContext.Object);

            // Mocking the ResourceManager wrapper behavior
            _mockResourceManager.Setup(rm => rm.UserId).Returns(123); 
            ResourceManager.SetHttpContextAccessor(_mockHttpContextAccessor.Object); 

            // Mock the GetCarrierNameFromCode method as it's now virtual
            var _mockEasyColisService = new Mock<EasyColisService>();
            _mockEasyColisService.Setup(service => service.GetCarrierNameFromCode(It.IsAny<string>()))
                .ReturnsAsync("Carrier Name");

            // Act
            var result = await _easyColisService.GetLatestPackForCustomerAsync(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result[0].CarrierCode.Should().Be("CARRIER123");
            result[1].CarrierCode.Should().Be("CARRIER456");
        }




        [Fact]
        public async Task GetCarrierNameFromCode_ShouldReturnUnknownCarrier()
        {
            // Arrange
            var carrierCode = "UNKNOWN";

            // Act
            var result = await _easyColisService.GetCarrierNameFromCode(carrierCode);

            // Assert
            result.Should().Be("Code transporteur inconnu");
        }

        [Fact]
        public async Task GetLatestPackForCustomerAsync_ShouldReturnEmptyList_WhenNoPacksFound()
        {
            // Arrange
            var query = new GetLatestPackForCustomerQuery
            {
               
            };

            var customerId = 1; 

            // Mock the ResourceManager to return a specific customerId
            _mockResourceManager.Setup(rm => rm.CustomerId).Returns(customerId);

            // Mocking AspNetRole 
            var mockRoles = new List<AspNetRole>
            {
                new AspNetRole { Name = "Admin" }
            };

            // Create a mock DbSet
            var mockRolesDbSet = mockRoles.AsQueryable().BuildMockDbSet();
            _mockCrossAccessRepository.Setup(x => x.GetQuery<AspNetRole>())
                .Returns(mockRolesDbSet.Object); 

            // Mock the QueryAsync method to return an empty list (no packs found)
            _mockRepository.Setup(x => x.QueryAsync<GetLatestPackForCustomerResult>(
                    EasyColisQueries.SQL_PACK_LATEST_GET,  
                    It.IsAny<object>(),  
                    It.IsAny<CommandType>() 
                ))
                .ReturnsAsync(new List<GetLatestPackForCustomerResult>());

            // Simulate the HTTP context (mock IHttpContextAccessor)
            var mockHttpContext = new Mock<HttpContext>();
            var mockRequest = new Mock<HttpRequest>();
            mockRequest.Setup(req => req.Headers["Customerid"]).Returns("1");
            mockHttpContext.Setup(ctx => ctx.Request).Returns(mockRequest.Object);
            _mockHttpContextAccessor.Setup(h => h.HttpContext).Returns(mockHttpContext.Object);

            // Mocking the ResourceManager wrapper behavior
            _mockResourceManager.Setup(rm => rm.UserId).Returns(123); 
            ResourceManager.SetHttpContextAccessor(_mockHttpContextAccessor.Object); 
            // Act
            var result = await _easyColisService.GetLatestPackForCustomerAsync(query, CancellationToken.None);

            // Assert
            result.Should().BeEmpty();
        }


    }
}
