using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Command;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Handler;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.StockageHandlerTests
{
    public class ValidateOrderReturnHandlerTests
    {
        private readonly Mock<IReturnService> _returnServiceMock;
        private readonly Mock<ILogger<ValidateOrderReturnHandler>> _loggerMock;
        private readonly ValidateOrderReturnHandler _handler;

        public ValidateOrderReturnHandlerTests()
        {
            _returnServiceMock = new Mock<IReturnService>();
            _loggerMock = new Mock<ILogger<ValidateOrderReturnHandler>>();
            _handler = new ValidateOrderReturnHandler(_returnServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsSuccess()
        {
            // Arrange
            var command = new ValidateOrderReturnCommand
            {
                OrderReturnId = 1,
                OrderNumber = "test"
            };
            var expectedResult = Result.Success("validated");

            _returnServiceMock
                .Setup(service => service.ValidateOrderReturnAsync(It.IsAny<ValidateOrderReturnCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("validated", result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenServiceThrowsException()
        {
            // Arrange
            var command = new ValidateOrderReturnCommand
            {
                OrderReturnId = 1,
                OrderNumber = "test"
            };
            var exceptionMessage = "Something went wrong";

            _returnServiceMock
                .Setup(service => service.ValidateOrderReturnAsync(It.IsAny<ValidateOrderReturnCommand>(), It.IsAny<CancellationToken>()))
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
