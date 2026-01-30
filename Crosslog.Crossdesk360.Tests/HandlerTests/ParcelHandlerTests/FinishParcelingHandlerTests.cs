using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
namespace Crosslog.Crossdesk360.Tests.HandlerTests.ParcelHandlerTests
{
    public class FinishParcelingHandlerTests
    {
        private readonly Mock<IParcelingService> _parcelingServiceMock = new();
        private readonly Mock<IMessageService> _messageServiceMock = new();
        private readonly Mock<IAuthService> _authServiceMock = new();
        private readonly Mock<IPrinterService> _printerServiceMock = new();
        private readonly Mock<ILogger<FinishParcelingHandler>> _loggerMock = new();

        private readonly FinishParcelingHandler _handler;

        public FinishParcelingHandlerTests()
        {
            _handler = new FinishParcelingHandler(
                _parcelingServiceMock.Object,
                _loggerMock.Object,
                _messageServiceMock.Object,
                _authServiceMock.Object,
                _printerServiceMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccessResult_WhenParcelingSucceeds()
        {
            // Arrange
            TestHttpContextHelper.SetUserName("test_user");
            var command = new FinishParcelingCommand
            {
                PrinterParcelName = "Zebra",
                CrossDesk360User = "test_user"
            };

            var token = "mocked_token";
            var printer = new PrinterAddress { Url = "http://printer-url", Format = "PDF" };
            var expectedResult = Result.Success(data: "parceling-done", message: "Finished");

            _authServiceMock
                .Setup(x => x.GetWarehouseAuthTokenAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(token);

            _printerServiceMock
                .Setup(x => x.GetPrintersAsync(command.PrinterParcelName))
                .ReturnsAsync(printer);

            _parcelingServiceMock
                .Setup(x => x.FinishParcelingAsync(It.IsAny<FinishParcelingCommand>(), token, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsSuccess.Should().BeTrue();
            result.Data.Should().Be("parceling-done");
            result.MetaMessage.Should().Contain("FinishParcelingAsync");
        }
    }
}
