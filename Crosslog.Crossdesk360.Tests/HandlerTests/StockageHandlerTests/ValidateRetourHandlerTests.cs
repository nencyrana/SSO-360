using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Command;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Handler;
using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.Extensions.Logging;
using Moq;
using Serilog;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.StockageHandlerTests
{
    public class ValidateRetourHandlerTests
    {
        private readonly Mock<IReturnService> _returnServiceMock;
        private readonly Mock<ILogger<ValidateRetourHandler>> _loggerMock;
        private readonly ValidateRetourHandler _handler;

        public ValidateRetourHandlerTests()
        {
            _returnServiceMock = new Mock<IReturnService>();
            _loggerMock = new Mock<ILogger<ValidateRetourHandler>>();
            _handler = new ValidateRetourHandler(_returnServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsSuccess()
        {
            // Arrange
            var command = new ValidateRetourCommand
            {
                Login = "test"
            };
            var expectedResult = Result.Success("retour validated");

            _returnServiceMock
                .Setup(service => service.ValidateRetourAsync(It.IsAny<ValidateRetourCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("retour validated", result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenServiceThrowsException()
        {
            // Arrange
            var command = new ValidateRetourCommand
            {
                Login = "test"
            };
            var exceptionMessage = "Service failure";

            _returnServiceMock
                .Setup(service => service.ValidateRetourAsync(It.IsAny<ValidateRetourCommand>(), It.IsAny<CancellationToken>()))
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
