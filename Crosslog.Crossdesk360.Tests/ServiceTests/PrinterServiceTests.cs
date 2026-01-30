using Moq;
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Infrastructure.Services;
using System.Linq.Expressions;
using FluentAssertions;
using MockQueryable;


namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class PrinterServiceTests
    {
        private readonly Mock<IRepositoryFactory> _mockRepositoryFactory;
        private readonly Mock<IRepository> _mockRepository;
        private readonly PrinterService _printerService;

        public PrinterServiceTests()
        {
            // Initialize mock repository and repository factory
            _mockRepositoryFactory = new Mock<IRepositoryFactory>();
            _mockRepository = new Mock<IRepository>();

            // Setup repository factory to return the mocked repository
            _mockRepositoryFactory.Setup(x => x.GlobalCustomerRepository()).Returns(_mockRepository.Object);

            // Initialize PrinterService with the mocked factory
            _printerService = new PrinterService(_mockRepositoryFactory.Object);
        }

        [Fact]
        public async Task GetPrintersAsync_ShouldReturnPrinter_WhenExists()
        {
            // Arrange
            var printerData = new PrinterAddress
            {
                PrinterAddressId = 1,
                Name = "Printer 1",
                Url = "123 Printer St"
            };

            // Mock the repository 
            var mockPrinterQuery = new[] { printerData }.AsQueryable();
            var mockDbSet = mockPrinterQuery.BuildMock();
            _mockRepository.Setup(x => x.GetQuery<PrinterAddress>()).Returns(mockDbSet);

            // Act
            var result = await _printerService.GetPrintersAsync("Printer 1");

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("Printer 1");
            result.Url.Should().Be("123 Printer St");
        }

        [Fact]
        public async Task GetPrintersAsync_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            var mockPrinterQuery = Enumerable.Empty<PrinterAddress>().AsQueryable();
            var mockDbSet = mockPrinterQuery.BuildMock();
            _mockRepository.Setup(x => x.GetQuery<PrinterAddress>()).Returns(mockDbSet);

            // Act
            var result = await _printerService.GetPrintersAsync("NonExistentPrinter");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetPrintersAsync_ShouldReturnNull_WhenNoPrintersMatch()
        {
            // Arrange
            var printerData = new PrinterAddress
            {
                PrinterAddressId = 1,
                Name = "Printer 1",
                Url = "123 Printer St"
            };

            // Mock repository setup
            var mockPrinterQuery = new[] { printerData }.AsQueryable();
            var mockDbSet = mockPrinterQuery.BuildMock();
            _mockRepository.Setup(x => x.GetQuery<PrinterAddress>()).Returns(mockDbSet);

            // Act
            var result = await _printerService.GetPrintersAsync("NonExistentPrinter");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetPrintersAsync_ShouldCallRepositoryOnce()
        {
            // Arrange
            var printerData = new PrinterAddress
            {
                PrinterAddressId = 1,
                Name = "Printer 1",
                Url = "123 Printer St"
            };

            var mockPrinterQuery = new[] { printerData }.AsQueryable();
            var mockDbSet = mockPrinterQuery.BuildMock();
            _mockRepository.Setup(x => x.GetQuery<PrinterAddress>()).Returns(mockDbSet);

            // Act
            await _printerService.GetPrintersAsync("Printer 1");

            // Assert
            _mockRepository.Verify(x => x.GetQuery<PrinterAddress>(), Times.Once);
        }
    }
}
