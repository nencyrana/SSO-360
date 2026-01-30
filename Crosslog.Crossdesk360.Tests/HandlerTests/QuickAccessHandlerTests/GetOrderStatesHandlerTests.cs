using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetOrderStates;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.QuickAccessHandlerTests
{
    public class GetOrderStatesHandlerTests
    {
        private readonly Mock<IQuickAccessService> _quickAccessServiceMock;
        private readonly Mock<ILogger<GetOrderStatesHandler>> _loggerMock;
        private readonly GetOrderStatesHandler _handler;

        public GetOrderStatesHandlerTests()
        {
            _quickAccessServiceMock = new Mock<IQuickAccessService>();
            _loggerMock = new Mock<ILogger<GetOrderStatesHandler>>();
            _handler = new GetOrderStatesHandler(_quickAccessServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsData()
        {
            // Arrange
            var query = new GetOrderStatesQuery();
            var expectedData = new List<GetOrderStatesResult>
        {
            new() { Code = "NEW", Label = "New Order" },
            new() { Code = "SHIPPED", Label = "Shipped" }
        };

            _quickAccessServiceMock
                .Setup(x => x.GetOrderStatesAsync(query, default))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedData, result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenExceptionThrown()
        {
            // Arrange
            var query = new GetOrderStatesQuery();
            var exceptionMessage = "Something went wrong";

            _quickAccessServiceMock
                .Setup(x => x.GetOrderStatesAsync(query, default))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            Assert.True(result.IsFailure);
            Assert.Contains(exceptionMessage, result.Error.Description);
        }
    }
}