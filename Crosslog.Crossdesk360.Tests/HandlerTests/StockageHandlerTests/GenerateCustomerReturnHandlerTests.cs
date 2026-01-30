using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Command;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Handler;
using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.StockageHandlerTests
{
    public class GenerateCustomerReturnHandlerTests
    {
        private readonly Mock<IReturnService> _returnServiceMock;
        private readonly Mock<ILogger<GenerateCustomerReturnHandler>> _loggerMock;
        private readonly GenerateCustomerReturnHandler _handler;

        public GenerateCustomerReturnHandlerTests()
        {
            _returnServiceMock = new Mock<IReturnService>();
            _loggerMock = new Mock<ILogger<GenerateCustomerReturnHandler>>();
            _handler = new GenerateCustomerReturnHandler(_returnServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsSuccess()
        {
            // Arrange
            var command = new GenerateCustomerReturnCommand
            {
                OrderNumber = "testOrder"
            };
            var expectedResult = Result.Success("return-id-123");

            _returnServiceMock
                .Setup(service => service.GenerateCustomerReturnAsync(It.IsAny<GenerateCustomerReturnCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedResult.Data, result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenExceptionThrown()
        {
            // Arrange
            var command = new GenerateCustomerReturnCommand();
            var exceptionMessage = "Service failure";

            _returnServiceMock
                .Setup(service => service.GenerateCustomerReturnAsync(It.IsAny<GenerateCustomerReturnCommand>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception(exceptionMessage));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("error", result.Error.Code);
            Assert.Equal(exceptionMessage, result.Error.Description);
        }
    }
}