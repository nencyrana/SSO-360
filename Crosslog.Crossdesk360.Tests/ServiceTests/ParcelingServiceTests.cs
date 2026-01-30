using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Application.Features.Parcel.Get;
using Crosslog.Crossdesk360.Application.Features.Parcel.GetPack;
using Crosslog.Crossdesk360.Cache.Abstractions;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Infrastructure.Services;
using Crosslog.Crossdesk360.Tests;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Refit;
using System.Data;
using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class ParcelingServiceTests
    {
        private readonly Mock<IRepositoryFactory> _mockRepositoryFactory;
        private readonly Mock<IRepository> _mockRepository;
        private readonly Mock<IMessageService> _mockMessageService;
        private readonly Mock<ICacheService> _mockCacheService;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly Mock<IFinishParcelingService> _mockFinishParcelingService;
        private readonly Mock<IToolsService> _mockToolsService;
        private readonly Mock<ILogger<FinishParcelingHandler>> _mockLogger;
        private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private readonly ParcelingService _parcelingService;

        public ParcelingServiceTests()
        {
            _mockRepositoryFactory = new Mock<IRepositoryFactory>();
            _mockRepository = new Mock<IRepository>();
            _mockMessageService = new Mock<IMessageService>();
            _mockCacheService = new Mock<ICacheService>();
            _mockConfiguration = new Mock<IConfiguration>();
            _mockFinishParcelingService = new Mock<IFinishParcelingService>();
            _mockToolsService = new Mock<IToolsService>();
            _mockLogger = new Mock<ILogger<FinishParcelingHandler>>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();

            // Setup static username testperson_testing
            var claims = new List<Claim> { new Claim(ClaimTypes.Name, "testperson_testing") };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);
            _mockHttpContextAccessor.Setup(x => x.HttpContext).Returns(new DefaultHttpContext { User = principal });
            ResourceManager.SetHttpContextAccessor(_mockHttpContextAccessor.Object);

            _mockRepositoryFactory.Setup(x => x.GlobalCustomerRepository()).Returns(_mockRepository.Object);

            _parcelingService = new ParcelingService(
                _mockRepositoryFactory.Object,
                _mockMessageService.Object,
                _mockCacheService.Object,
                _mockConfiguration.Object,
                _mockFinishParcelingService.Object,
                _mockToolsService.Object,
                _mockLogger.Object);
        }

        [Fact]
        public async Task GetParcelingOrderInformationAsync_ShouldReturnError_WhenBoxNumberInvalid()
        {
            // Arrange
            var boxNumber = "INVALID_123";
            var warehouseId = 1;

            _mockRepository.Setup(x => x.QueryAsync<OrderDetail>(
                It.IsAny<string>(),
                It.IsAny<object>(), It.IsAny<CommandType>()))
                .ReturnsAsync(new List<OrderDetail>());

            _mockMessageService.Setup(x => x.GetErrorMessage(ClientErrors.ProductIsNotBeingPacked))
                .ReturnsAsync(new Error("404", "Product not being packed"));

            // Act
            var result = await _parcelingService.GetParcelingOrderInformationAsync(boxNumber, warehouseId);

            // Assert
            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("404");
        }

        [Fact]
        public async Task LockRecordAsync_ShouldUseStaticUsername_ForLocking()
        {
            // Arrange
            var lockRecord = new LockRecord
            {
                CustomerId = 1,
                Login = "testperson_testing", // Will be split to "testperson"
                LockType = "TestLock",
                Identifiant = "TEST123",
                IsCritical = true
            };

            _mockRepository.Setup(x => x.QueryAsync<RecordLock>(
                It.IsAny<string>(),
                It.IsAny<object>(), It.IsAny<CommandType>()))
                .ReturnsAsync(new List<RecordLock>());

            _mockMessageService.Setup(x => x.GetErrorMessage(ClientErrors.Duplicateentry))
                .ReturnsAsync(new Error("409", "Duplicate entry"));

            // Act
            var result = await _parcelingService.LockRecordAsync(lockRecord);

            // Assert
            result.IsSuccess.Should().BeTrue();
            _mockRepository.Verify(x => x.QueryAsync<RecordLock>(
                It.IsAny<string>(),
                It.Is<object>(p =>
                    p.GetType().GetProperty("Login").GetValue(p).ToString() == "testperson"), It.IsAny<CommandType>()),
                Times.Once);
        }

        [Fact]
        public async Task FinishParcelingAsync_ShouldCallFinishService_WithAuthToken()
        {
            // Arrange
            var command = new FinishParcelingCommand();
            var authToken = "test_token";

            // Mock the HttpResponseMessage (simulate an HTTP OK response)
            var mockHttpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("Success") 
            };

            // Create an instance of ApiResponse<List<FinishParcelingResult>>
            var mockApiResponse = new ApiResponse<List<FinishParcelingResult>>(
                mockHttpResponseMessage,
                new List<FinishParcelingResult>
                {
            new FinishParcelingResult { PackRetailEntities = new List<PackRetailEntity>{ }, PackageType=new PackageTypeEntity{ } }
                },
                new RefitSettings()
            );

            // Mock the FinishParcelingAsync method in the service
            _mockFinishParcelingService.Setup(x => x.FinishParcelingAsync(command, authToken))
                .ReturnsAsync(mockApiResponse);  

            // Mock the GetSuccessMessage method for success message retrieval
            _mockMessageService.Setup(x => x.GetSuccessMessage(SuccessResult.FinishParceling))
                .ReturnsAsync("Parceling finished successfully");

            // Act
            var result = await _parcelingService.FinishParcelingAsync(command, authToken);

            // Assert
            result.IsSuccess.Should().BeTrue();  
            _mockFinishParcelingService.Verify(x => x.FinishParcelingAsync(command, authToken), Times.Once); 
        }



        [Fact]
        public async Task GetPackDetails_ShouldReturnPackDetails_ForCustomer()
        {
            // Arrange
            var customerId = 1;
            var expectedResult = new List<GetPackDetailsResult>
            {
                new GetPackDetailsResult { OrderId = 1, PackNumber = "PACK123" }
            };

            _mockRepository.Setup(x => x.QueryAsync<GetPackDetailsResult>(
                It.IsAny<string>(),
                It.IsAny<object>(),
               It.IsAny<CommandType>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _parcelingService.GetPackDetails(customerId);

            // Assert
            result.Should().HaveCount(1);
            result[0].PackNumber.Should().Be("PACK123");
            _mockRepository.Verify(x => x.QueryAsync<GetPackDetailsResult>(
                It.IsAny<string>(),
                It.Is<object>(p => (int)p.GetType().GetProperty("CustomerId").GetValue(p) == 1),
                It.IsAny<CommandType>()
                ));
        }

        [Fact]
        public async Task GetParcelingAsync_ShouldReturnParcelingData_ForOrder()
        {
            // Arrange
            var orderNumber = "ORDER123";
            var customerId = 1;
            var expectedResult = new List<Parceling>
            {
                new Parceling { ProductCode = "PROD1", Quantity = 1 }
            };

            _mockRepository.Setup(x => x.QueryAsync<Parceling>(
                It.IsAny<string>(),
                It.Is<object>(p =>
                    p.GetType().GetProperty("OrderNumber").GetValue(p).ToString() == orderNumber &&
                    (int)p.GetType().GetProperty("CustomerId").GetValue(p) == customerId), It.IsAny<CommandType>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _parcelingService.GetParcelingAsync(orderNumber, customerId);

            // Assert
            result.Should().HaveCount(1);
            result[0].ProductCode.Should().Be("PROD1");
        }

        [Fact]
        public void IsIdentifiantBac_ShouldReturnTrue_ForValidBacPrefix()
        {
            // Arrange
            var validBac = "BAC_123";
            var invalidBac = "INVALID_123";

            // Act & Assert
            _parcelingService.IsIdentifiantBac(validBac).Should().BeTrue();
            _parcelingService.IsIdentifiantBac(invalidBac).Should().BeFalse();
        }
    }
}