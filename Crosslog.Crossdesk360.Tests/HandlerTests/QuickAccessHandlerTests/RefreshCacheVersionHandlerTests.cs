using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.RefreshCacheVersion;
using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.QuickAccessHandlerTests
{
    public class RefreshCacheVersionHandlerTests
    {
        private readonly Mock<IQuickAccessService> _quickAccessServiceMock;
        private readonly Mock<ILogger<RefreshCacheVersionHandler>> _loggerMock;
        private readonly RefreshCacheVersionHandler _handler;

        public RefreshCacheVersionHandlerTests()
        {
            _quickAccessServiceMock = new Mock<IQuickAccessService>();
            _loggerMock = new Mock<ILogger<RefreshCacheVersionHandler>>();
            _handler = new RefreshCacheVersionHandler(_quickAccessServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ReturnsSuccess_WhenServiceExecutesSuccessfully()
        {
            // Arrange
            var command = new RefreshCacheVersionCommand { Key = "CountryList" };

            _quickAccessServiceMock
                .Setup(service => service.RefreshCacheVersionAsync(command.Key, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Null(result.Message);
            Assert.Null(result.Data);
            Assert.Equal(Error.None, result.Error);
        }

        [Fact]
        public async Task Handle_ReturnsFailure_WhenServiceThrowsException()
        {
            // Arrange
            var command = new RefreshCacheVersionCommand { Key = "CarrierList" };
            var exceptionMessage = "Redis unavailable";

            _quickAccessServiceMock
                .Setup(service => service.RefreshCacheVersionAsync(command.Key, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsFailure);
            Assert.Contains(exceptionMessage, result.Error.Description);
        }
    }
}