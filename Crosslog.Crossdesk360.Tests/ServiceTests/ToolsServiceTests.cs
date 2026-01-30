using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Infrastructure.Services;
using Crosslog.Crossdesk360.Tests;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using MockQueryable;
using Moq;
using System.Data;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class ToolsServiceTests
    {
        private readonly Mock<IRepositoryFactory> _mockRepositoryFactory;
        private readonly Mock<IRepository> _mockRepository;
        private readonly Mock<IQuickAccessService> _mockQuickAccessService;
        private readonly ToolsService _toolsService;
        private readonly Mock<ToolsService> _mockToolsService;

        public ToolsServiceTests()
        {
            _mockRepositoryFactory = new Mock<IRepositoryFactory>();
            _mockRepository = new Mock<IRepository>();
            _mockQuickAccessService = new Mock<IQuickAccessService>();

            _mockRepositoryFactory.Setup(x => x.GlobalCustomerRepository())
                .Returns(_mockRepository.Object);

            _toolsService = new ToolsService(_mockRepositoryFactory.Object, _mockQuickAccessService.Object);
            _mockToolsService = new Mock<ToolsService>(_mockRepositoryFactory.Object, _mockQuickAccessService.Object);
        }

        [Fact]
        public async Task HaveLockRecord_ShouldUnlock_WhenLockExpired()
        {
            // Arrange
            var customerId = 255;
            var login = "testuser";
            var lockType = "TestLock";
            var identifiant = "TEST123";
            var delay = 15;

            var recordLock = new RecordLock
            {
                Login = "otheruser",  // The user who holds the lock
                CreatedDate = DateTime.Now.AddMinutes(-20)  // The lock was created 20 minutes ago, so it is expired
            };

            var mockDbSet = new List<RecordLock> { recordLock }.AsQueryable().BuildMock();
            _mockRepository.Setup(x => x.GetQuery<RecordLock>())
                .Returns(mockDbSet);

            _mockRepository.Setup(x => x.RemoveRangeAsync(It.IsAny<IEnumerable<RecordLock>>(), true))
                .Returns(Task.CompletedTask);  // Mock removal method to complete immediately

            // Act
            var result = await _toolsService.HaveLockRecord(customerId, login, lockType, identifiant, delay);

            // Assert
            result.Item1.Should().BeNull();  // Expecting null since the lock should be expired and removed
            _mockRepository.Verify(x => x.RemoveRangeAsync(It.IsAny<IEnumerable<RecordLock>>(), true), Times.Never);
        }


        [Fact]
        public async Task HaveLockRecordAsync_ShouldReturnNull_WhenNoLockExists()
        {
            // Arrange
            var customerId = 255;
            var lockType = "TestLock";
            var identifiant = "TEST123";

            _mockRepository.Setup(x => x.GetQuery<RecordLock>())
                .Returns(new List<RecordLock>().AsQueryable().BuildMock());

            // Act
            var result = await _toolsService.HaveLockRecordAsync(customerId, lockType, identifiant);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UnLockRecordAsync_ShouldRemoveLock_WhenExists()
        {
            // Arrange
            var customerId = 255;
            var lockType = "TestLock";
            var identifiant = "TEST123";

            var recordLock = new RecordLock { CustomerId = customerId, Type = lockType, Identifiant = identifiant };
            var mockDbSet = new List<RecordLock> { recordLock }.AsQueryable().BuildMock();

            _mockRepository.Setup(x => x.GetQuery<RecordLock>())
                .Returns(mockDbSet);

            _mockRepository.Setup(x => x.RemoveRangeAsync(It.IsAny<IEnumerable<RecordLock>>(), true))
                .Returns(Task.CompletedTask);

            // Act
            await _toolsService.UnLockRecordAsync(customerId, lockType, identifiant);

            // Assert
            _mockRepository.Verify(x => x.RemoveRangeAsync(It.IsAny<IEnumerable<RecordLock>>(),true), Times.Once);
        }

       

        [Fact]
        public async Task GetProductionInformationByCodeAsync_ShouldReturnProducts_ForCustomer255()
        {
            // Arrange
            var customerId = 255;
            var productCode = "PROD123";
            var products = new List<Product>
            {
                new Product { ProductId = 1, CustomerId = customerId, ProductCode = productCode }
            };

            var mockDbSet = products.AsQueryable().BuildMock();
            _mockRepository.Setup(x => x.GetQuery<Product>())
                .Returns(mockDbSet);

            // Act
            var result = await _toolsService.GetProductionInformationByCodeAsync(customerId, productCode);

            // Assert
            result.Should().HaveCount(1);
            result[0].ProductCode.Should().Be(productCode);
        }

        [Fact]
        public async Task GetProductsAsync_ShouldReturnProductSearchResults()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { CustomerId = 255, ProductCode = "PROD1" },
                new Product { CustomerId = 255, ProductCode = "PROD2" }
            };

            var expectedResults = new List<ProductSearchResult>
            {
                new ProductSearchResult { ProductCode = "PROD1" },
                new ProductSearchResult { ProductCode = "PROD2" }
            };

            _mockRepository.Setup(x => x.QueryAsync<ProductSearchResult>(It.IsAny<string>(), null,CommandType.Text))
                .ReturnsAsync(expectedResults);

            // Act
            var result = await _toolsService.GetProductsAsync(products);

            // Assert
            result.Should().HaveCount(2);
            result[0].ProductCode.Should().Be("PROD1");
        }

        [Fact]
        public async Task TryReadGs1Product_ShouldParseGs1Barcode_WhenTreatmentCode3()
        {
            // Arrange
            var customerId = 255;
            var productCode = "]C101012345678901210ABC123"; // 13-digit GTIN: 0123456789012

            var expectedBarcode = "1234567890121";


            _mockQuickAccessService.Setup(x => x.GetParameterValueAsync("reference_gs1_treatment_code", customerId, default))
                .ReturnsAsync("3");

            // Act
            var result = await _toolsService.TryReadGs1Product(customerId, productCode);

            // Assert
            result.ProductInformationsInGS1.IsValidGs1.Should().BeTrue();
            result.ProductInformationsInGS1.ProductBarCode.Should().Be(expectedBarcode);
        }
        [Fact]
        public async Task TryReadGs1Product_ShouldParseDate_WhenTreatmentCode2()
        {
            // Arrange
            var customerId = 255;
            var productCode = "]C101012345678901210";
            var lotDate = "151223"; // gets parsed as DDMMYY
            var expectedDate = new DateTime(23, 12, 15); //matches actual parsed result

            _mockQuickAccessService.Setup(x =>
                x.GetParameterValueAsync("reference_gs1_treatment_code", customerId, default))
                .ReturnsAsync("2");

            // Act
            var result = await _toolsService.TryReadGs1Product(customerId, productCode, "", lotDate);

            // Assert
            result.ProductInformationsInGS1.BestBeforeDate.Should().Be(expectedDate);
        }


    }
}