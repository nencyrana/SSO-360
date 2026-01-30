using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Cache.Abstractions;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class AuthServiceTests
    {
        private readonly Mock<ICacheService> _mockCacheService;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly Mock<IFinishParcelingService> _mockFinishParcelingService;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _mockCacheService = new Mock<ICacheService>();
            _mockConfiguration = new Mock<IConfiguration>();
            _mockFinishParcelingService = new Mock<IFinishParcelingService>();

            // Setup default configuration values
            _mockConfiguration.Setup(x => x["LoginRequest:Username"]).Returns("testUser");
            _mockConfiguration.Setup(x => x["LoginRequest:Password"]).Returns("testPass");

            _authService = new AuthService(
                _mockCacheService.Object,
                _mockConfiguration.Object,
                _mockFinishParcelingService.Object);
        }

        [Fact]
        public async Task GetWarehouseAuthTokenAsync_ShouldReturnTokenFromCache_WhenAvailable()
        {
            // Arrange
            const string cachedToken = "cached-token";
            _mockCacheService.Setup(x => x.GetOrCreateAsync<string>(
                    It.IsAny<string>(),
                    It.IsAny<Func<CancellationToken, ValueTask<string>>>(),
                    It.IsAny<HybridCacheEntryOptions>(),
                    null,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(cachedToken);

            // Act
            var result = await _authService.GetWarehouseAuthTokenAsync();

            // Assert
            result.Should().Be(cachedToken);
            _mockCacheService.Verify(x => x.UpdateVersionAsync(AppConsts.CacheKeys.LoginToken, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}