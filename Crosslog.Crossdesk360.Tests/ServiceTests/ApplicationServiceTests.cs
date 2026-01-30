using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using Crosslog.Crossdesk360.Cache.Abstractions;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Infrastructure.Services;
using FluentAssertions;
using Moq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class ApplicationServiceTests
    {
        private readonly Mock<IRepositoryFactory> _mockRepositoryFactory;
        private readonly Mock<IRepository> _mockRepository;
        private readonly Mock<ICacheService> _mockCacheService;
        private readonly ApplicationService _applicationService;

        public ApplicationServiceTests()
        {
            _mockRepositoryFactory = new Mock<IRepositoryFactory>();
            _mockRepository = new Mock<IRepository>();
            _mockCacheService = new Mock<ICacheService>();

            _mockRepositoryFactory.Setup(x => x.CrossAccessRepository()).Returns(_mockRepository.Object);
            _applicationService = new ApplicationService(_mockRepositoryFactory.Object, _mockCacheService.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnApplicationsFromCache_WhenAvailable()
        {
            // Arrange
            var cachedApplications = new List<ApplicationResult>
            {
                new ApplicationResult { ApplicationId = 1, Name = "App 1" },
                new ApplicationResult { ApplicationId = 2, Name = "App 2" }
            };

            _mockCacheService.Setup(x => x.GetOrCreateAsync<List<ApplicationResult>>(
                    It.IsAny<string>(),
                    It.IsAny<Func<CancellationToken, ValueTask<List<ApplicationResult>?>>>(),
                    null, null, It.IsAny<CancellationToken>())
                ).ReturnsAsync(cachedApplications);

            // Act
            var result = await _applicationService.GetAllAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result[0].Name.Should().Be("App 1");
            _mockCacheService.Verify(x => x.GetOrCreateAsync<List<ApplicationResult>>(It.IsAny<string>(), It.IsAny<Func<CancellationToken, ValueTask<List<ApplicationResult>?>>>(), null, null, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task GetApplicationAsync_ShouldReturnApplicationsFromRepository()
        {
            // Arrange
            var applicationsFromRepo = new List<Domain.Models.Application>
            {
                new Domain.Models.Application { ApplicationId = 1, Name = "App 1" },
                new Domain.Models.Application { ApplicationId = 2, Name = "App 2" }
            }.AsQueryable();

            var mockDbSet = applicationsFromRepo.BuildMockDbSet();
            _mockRepository.Setup(x => x.GetQuery<Domain.Models.Application>())
                .Returns(mockDbSet.Object);

            // Act
            var result = await _applicationService.GetApplicationAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result[0].Name.Should().Be("App 1");
            result[1].Name.Should().Be("App 2");
        }

        [Fact]
        public async Task GetAllAsync_ShouldHandleCacheErrorGracefully()
        {
            // Arrange
            _mockCacheService.Setup(x => x.GetOrCreateAsync<List<ApplicationResult>>(
                    It.IsAny<string>(),
                    It.IsAny<Func<CancellationToken, ValueTask<List<ApplicationResult>?>>>(),
                    null, null, It.IsAny<CancellationToken>())
                ).ThrowsAsync(new Exception("Cache error"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _applicationService.GetAllAsync());
        }
    }
}
