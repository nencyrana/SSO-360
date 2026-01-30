using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Command;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Handler;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.StockageHandlerTests
{
    public class UpdateOrderReturnHandlerTests
    {
        private readonly Mock<IReturnService> _returnServiceMock;
        private readonly Mock<ILogger<UpdateOrderReturnHandler>> _loggerMock;
        private readonly UpdateOrderReturnHandler _handler;

        public UpdateOrderReturnHandlerTests()
        {
            _returnServiceMock = new Mock<IReturnService>();
            _loggerMock = new Mock<ILogger<UpdateOrderReturnHandler>>();
            _handler = new UpdateOrderReturnHandler(_returnServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsSuccessfully()
        {
            // Arrange
            var command = new UpdateOrderReturnCommand();
            bool expectedData = true;

            _returnServiceMock
                .Setup(service => service.UpdateOrderReturnAsync(It.IsAny<UpdateOrderReturnCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedData, result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenServiceThrowsException()
        {
            // Arrange
            var command = new UpdateOrderReturnCommand();
            var exceptionMessage = "Service error";

            _returnServiceMock
                .Setup(service => service.UpdateOrderReturnAsync(It.IsAny<UpdateOrderReturnCommand>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("error", result.Error.Code);
            Assert.Equal(exceptionMessage, result.Error.Description);
        }
    }
}
