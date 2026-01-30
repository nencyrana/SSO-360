using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Warehouse.GetWarehouse;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Infrastructure.Services;
using FluentAssertions;
using MockQueryable;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class WarehouseServiceTests
    {
        private readonly Mock<IRepositoryFactory> _mockRepositoryFactory;
        private readonly Mock<IRepository> _mockRepository;
        private readonly WarehouseService _warehouseService;

        public WarehouseServiceTests()
        {
            _mockRepositoryFactory = new Mock<IRepositoryFactory>();
            _mockRepository = new Mock<IRepository>();

            _mockRepositoryFactory.Setup(x => x.GlobalCustomerRepository()).Returns(_mockRepository.Object);
            _warehouseService = new WarehouseService(_mockRepositoryFactory.Object);
        }

        [Fact]
        public async Task GetWarehouseAsync_ShouldReturnWarehouseData_WhenExists()
        {
            // Arrange
            var warehousesFromRepo = new List<Warehouse>
            {
                new Warehouse { WarehouseId = 52, Name = "Main Warehouse" }
            }.AsQueryable();

            // Mocking the DbSet
            var mockDbSet = warehousesFromRepo.BuildMock();
            _mockRepository.Setup(x => x.GetQuery<Warehouse>())
                .Returns(mockDbSet);

            // Act
            var result = await _warehouseService.GetWarehouseAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
            result[0].Id.Should().Be(52);
            result[0].Name.Should().Be("Main Warehouse");
        }

        [Fact]
        public async Task GetWarehouseAsync_ShouldReturnEmptyList_WhenNoWarehouseFound()
        {
            // Arrange
            var warehousesFromRepo = new List<Warehouse>().AsQueryable(); 

            // Mocking the DbSet 
            var mockDbSet = warehousesFromRepo.BuildMock();
            _mockRepository.Setup(x => x.GetQuery<Warehouse>())
                .Returns(mockDbSet);

            // Act
            var result = await _warehouseService.GetWarehouseAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetWarehouseAsync_ShouldThrowException_WhenRepositoryFails()
        {
            // Arrange
            _mockRepository.Setup(x => x.GetQuery<Warehouse>())
                .Throws<Exception>(); // Simulate a failure in the repository

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _warehouseService.GetWarehouseAsync());
        }
    }
}
