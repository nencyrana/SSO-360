using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Parcel.Get;
using Crosslog.Crossdesk360.Application.Features.Warehouse.GetWarehouse;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.WarehouseHandlerTests
{
    public class GetWarehouseHandlerTests
    {
        private readonly Mock<IWarehouseService> _warehouseServiceMock;
        private readonly Mock<ILogger<GetParcelingOrderInformationHandler>> _loggerMock;
        private readonly GetWarehouseHandler _handler;

        public GetWarehouseHandlerTests()
        {
            _warehouseServiceMock = new Mock<IWarehouseService>();
            _loggerMock = new Mock<ILogger<GetParcelingOrderInformationHandler>>();
            _handler = new GetWarehouseHandler(_loggerMock.Object, _warehouseServiceMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsData()
        {
            // Arrange
            var query = new GetWarehouseQuery();
            var warehouseList = new List<WarehouseResult>
            {
                new WarehouseResult { Id = 1, Name = "Warehouse A" },
                new WarehouseResult { Id = 2, Name = "Warehouse B" }
            };

            _warehouseServiceMock
                .Setup(service => service.GetWarehouseAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(warehouseList);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(warehouseList, result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenServiceThrowsException()
        {
            // Arrange
            var query = new GetWarehouseQuery();
            var errorMessage = "Something went wrong";

            _warehouseServiceMock
                .Setup(service => service.GetWarehouseAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(errorMessage));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("error", result.Error.Code);
            Assert.Equal(errorMessage, result.Error.Description);
        }
    }
}
