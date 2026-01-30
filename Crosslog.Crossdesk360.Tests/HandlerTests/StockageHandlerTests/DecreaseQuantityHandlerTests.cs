using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Command;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Handler;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Infrastructure.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.StockageHandlerTests
{
    public class DecreaseQuantityHandlerTests
    {
        private readonly Mock<IReturnService> _returnServiceMock;
        private readonly Mock<ILogger<DecreaseQuantityHandler>> _loggerMock;
        private readonly DecreaseQuantityHandler _handler;

        public DecreaseQuantityHandlerTests()
        {
            _returnServiceMock = new Mock<IReturnService>();
            _loggerMock = new Mock<ILogger<DecreaseQuantityHandler>>();
            _handler = new DecreaseQuantityHandler(_returnServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsTrue()
        {
            // Arrange
            TestHttpContextHelper.SetCustomerIdHeader(123);
            var command = new DecreaseQuantityCommand
            {
                OrderReturnId = 123,
                OrderNumber = "testOrder"
            };
            _returnServiceMock
                .Setup(service => service.DecreaseQuantityAsync(It.IsAny<DecreaseQuantityCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True((bool)result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenExceptionIsThrown()
        {
            // Arrange
            TestHttpContextHelper.SetCustomerIdHeader(123);

            var command = new DecreaseQuantityCommand
            {
                OrderReturnId = 123,
                OrderNumber = "testOrder"
            };

            _returnServiceMock
                .Setup(service => service.DecreaseQuantityAsync(It.IsAny<DecreaseQuantityCommand>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database failure"));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.NotNull(result.Error);
            Assert.Equal("error", result.Error.Code);
            Assert.Equal("Database failure", result.Error.Description);
        }

    }
}
