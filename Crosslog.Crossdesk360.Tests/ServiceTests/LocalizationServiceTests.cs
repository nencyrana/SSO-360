using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Localization.Add;
using Crosslog.Crossdesk360.Application.Features.Localization.GetLanguage;
using Crosslog.Crossdesk360.Application.Features.Localization.Update;
using Crosslog.Crossdesk360.Cache.Abstractions;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Infrastructure.Services;
using Crosslog.Crossdesk360.Domain.Helpers;
using FluentAssertions;
using Moq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using System.Reflection;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class LocalizationServiceTests
    {
        private readonly Mock<IRepositoryFactory> _mockRepositoryFactory;
        private readonly Mock<IRepository> _mockRepository;
        private readonly Mock<ICacheService> _mockCacheService;
        private readonly LocalizationService _localizationService;
        private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private readonly Mock<ClaimsPrincipal> _mockClaimsPrincipal;
        private readonly Mock<ClaimsIdentity> _mockClaimsIdentity;

        public LocalizationServiceTests()
        {
            _mockRepositoryFactory = new Mock<IRepositoryFactory>();
            _mockRepository = new Mock<IRepository>();
            _mockCacheService = new Mock<ICacheService>();

            _mockRepositoryFactory.Setup(x => x.CrossAccessRepository()).Returns(_mockRepository.Object);

            _localizationService = new LocalizationService(_mockRepositoryFactory.Object, _mockCacheService.Object);
        }

        [Fact]
        public async Task GetLocalizationAsync_ShouldReturnLocalizationLabels()
        {
            // Arrange
            var testData = new List<LocalizationLabel>
            {
                new LocalizationLabel
                {
                    LocalizationLabelId = 1,
                    Code = "TEST_CODE",
                    ApplicationId = 1,
                    Localization = new List<Localization>
                    {
                        new Localization
                        {
                            LocalizationLabelId = 1,
                            LanguageId = 1,
                            Text = "Test Text",
                            Language = new Language { LanguageId = 1, Name = "English", Code = "en" }
                        }
                    },
                    Applications = new Crosslog.Crossdesk360.Domain.Models.Application { ApplicationId = 1, Name = "Test App" }
                }
            }.AsQueryable();

            var mockDbSet = testData.BuildMockDbSet();
            _mockRepository.Setup(x => x.GetQuery<LocalizationLabel>()).Returns(mockDbSet.Object);

            // Act
            var result = await _localizationService.GetLocalizationAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
            result[0].Code.Should().Be("TEST_CODE");
            result[0].Localization.Should().HaveCount(1);
            result[0].Localization[0].Text.Should().Be("Test Text");
        }

        [Fact]
        public async Task AddLocalizationAsync_ShouldAddNewLocalization_WhenCodeDoesNotExist()
        {
            // Arrange
            TestHttpContextHelper.SetUserId(255);
            var command = new AddLocalizationCommand
            {
                Code = "NEW_CODE",
                ApplicationId = 1,
                Translations = new List<LocalizationInput>
                {
                    new LocalizationInput { LanguageId = 1, Text = "New Text" }
                }
            };

            var emptyLabels = new List<LocalizationLabel>().AsQueryable();
            var mockLabelDbSet = emptyLabels.BuildMockDbSet();

            var languages = new List<Language>
            {
                new Language { LanguageId = 1, Name = "English", Code = "en" }
            }.AsQueryable();
            var mockLanguageDbSet = languages.BuildMockDbSet();

            _mockRepository.SetupSequence(x => x.GetQuery<LocalizationLabel>())
                .Returns(mockLabelDbSet.Object) // For checking existing label
                .Returns(mockLabelDbSet.Object); // For getting all labels after add

            _mockRepository.Setup(x => x.GetQuery<Language>()).Returns(mockLanguageDbSet.Object);
            _mockRepository
                 .Setup(x => x.AddAsync(It.IsAny<LocalizationLabel>(), It.IsAny<bool>()))
                 .Callback<LocalizationLabel, bool>((entity, _) =>
                 {
                     entity.LocalizationLabelId = 123; // simulate DB-generated ID
                 })
                 .Returns(Task.CompletedTask);

            _mockRepository.Setup(x => x.SaveChangesAsync(default)).Returns(Task.FromResult(1));
            _mockRepository.Setup(x =>
                x.ExecuteInTransactionAsync<int?>(It.IsAny<Func<Task<int?>>>()))
                .Returns((Func<Task<int?>> func) => func());

            // Act
            var result = await _localizationService.AddLocalizationAsync(command);

            // Assert
            result.Should().NotBeNull();
            result.Should().Be(123);
            _mockRepository.Verify(x => x.AddAsync(It.IsAny<LocalizationLabel>(), false), Times.Once);
            _mockRepository.Verify(x => x.SaveChangesAsync(default), Times.Once);

        }

        [Fact]
        public async Task AddLocalizationAsync_ShouldReturnNull_WhenCodeExists()
        {
            // Arrange
            var command = new AddLocalizationCommand
            {
                Code = "EXISTING_CODE",
                ApplicationId = 1,
                Translations = new List<LocalizationInput>()
            };

            var existingLabels = new List<LocalizationLabel>
    {
        new LocalizationLabel { Code = "EXISTING_CODE", ApplicationId = 1 }
    }.AsQueryable();

            var mockDbSet = existingLabels.BuildMockDbSet();
            _mockRepository.Setup(x => x.GetQuery<LocalizationLabel>())
                .Returns(mockDbSet.Object);

            // Act
            var result = await _localizationService.AddLocalizationAsync(command);

            // Assert
            result.Should().BeNull();
            _mockRepository.Verify(x => x.AddAsync(It.IsAny<LocalizationLabel>(), It.IsAny<bool>()), Times.Never());

        }


        [Fact]
        public async Task GetLocalizationByIdAsync_ShouldReturnLabel_WhenExists()
        {
            // Arrange
            var testData = new List<LocalizationLabel>
            {
                new LocalizationLabel
                {
                    LocalizationLabelId = 1,
                    Code = "TEST_CODE",
                    Localization = new List<Localization>
                    {
                        new Localization { LanguageId = 1, Text = "Test Text" }
                    }
                }
            }.AsQueryable();

            var mockDbSet = testData.BuildMockDbSet();
            _mockRepository.Setup(x => x.GetQuery<LocalizationLabel>()).Returns(mockDbSet.Object);

            // Act
            var result = await _localizationService.GetLocalizationByIdAsync(1);

            // Assert
            result.Should().NotBeNull();
            result.Code.Should().Be("TEST_CODE");
            result.Localization.Should().HaveCount(1);
        }

        [Fact]
        public async Task GetLocalizationByIdAsync_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            var emptyData = new List<LocalizationLabel>().AsQueryable();
            var mockDbSet = emptyData.BuildMockDbSet();
            _mockRepository.Setup(x => x.GetQuery<LocalizationLabel>()).Returns(mockDbSet.Object);

            // Act
            var result = await _localizationService.GetLocalizationByIdAsync(999);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetLanguageAsync_ShouldReturnLanguages()
        {
            // Arrange
            var languages = new List<Language>
            {
                new Language { LanguageId = 1, Name = "English", Code = "en" }
            }.AsQueryable();

            var mockDbSet = languages.BuildMockDbSet();
            _mockRepository.Setup(x => x.GetQuery<Language>()).Returns(mockDbSet.Object);

            // Act
            var result = await _localizationService.GetLanguageAsync();

            // Assert
            result.Should().HaveCount(1);
            result[0].Name.Should().Be("English");
        }

        [Fact]
        public async Task UpdateLocalizationAsync_ShouldReturnFalse_WhenLabelNotFound()
        {
            // Arrange
            var command = new UpdateLocalizationCommand { LocalizationLabelId = 999 };
            var emptyData = new List<LocalizationLabel>().AsQueryable();
            var mockDbSet = emptyData.BuildMockDbSet();
            _mockRepository.Setup(x => x.GetQuery<LocalizationLabel>()).Returns(mockDbSet.Object);

            // Act
            var result = await _localizationService.UpdateLocalizationAsync(command);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task UpdateLocalizationAsync_ShouldReturnFalse_WhenCodeExistsInOtherLabel()
        {
            // Arrange
            var existingLabel = new LocalizationLabel { LocalizationLabelId = 1, Code = "OLD_CODE", ApplicationId = 1 };
            var conflictingLabel = new LocalizationLabel { LocalizationLabelId = 2, Code = "NEW_CODE", ApplicationId = 1 };

            var command = new UpdateLocalizationCommand
            {
                LocalizationLabelId = 1,
                Code = "NEW_CODE",
                ApplicationId = 1,
                Translations = new List<LocalizationInput>()
            };

            var labels = new List<LocalizationLabel> { existingLabel }.AsQueryable();
            var mockLabelDbSet = labels.BuildMockDbSet();

            var conflictingLabels = new List<LocalizationLabel> { conflictingLabel }.AsQueryable();
            var mockConflictingDbSet = conflictingLabels.BuildMockDbSet();

            _mockRepository.SetupSequence(x => x.GetQuery<LocalizationLabel>())
                .Returns(mockLabelDbSet.Object) // For getting existing label
                .Returns(mockConflictingDbSet.Object); // For checking code uniqueness

            // Act
            var result = await _localizationService.UpdateLocalizationAsync(command);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteLocalizationAsync_ShouldReturnFalse_WhenLabelNotFound()
        {
            // Arrange
            var emptyData = new List<LocalizationLabel>().AsQueryable();
            var mockDbSet = emptyData.BuildMockDbSet();
            _mockRepository.Setup(x => x.GetQuery<LocalizationLabel>()).Returns(mockDbSet.Object);

            // Act
            var result = await _localizationService.DeleteLocalizationAsync(999);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task GetLocalizationCacheAsync_ShouldReturnFromCache_WhenAvailable()
        {
            // Arrange
            var cachedData = new List<LocalizationLabelResult>
    {
        new LocalizationLabelResult { LocalizationLabelId = 1, Code = "CACHED_CODE" }
    };

            _mockCacheService.Setup(x => x.GetOrCreateAsync<List<LocalizationLabelResult>>(
                    It.IsAny<string>(),
                    It.IsAny<Func<CancellationToken, ValueTask<List<LocalizationLabelResult>?>>>(),
                    null,
                    null,
                    It.IsAny<CancellationToken>()
                ))
                .ReturnsAsync(cachedData);

            // Act
            var result = await _localizationService.GetLocalizationCacheAsync();

            // Assert
            result.Should().BeEquivalentTo(cachedData);

            // Verify the mock method was called exactly once
            _mockCacheService.Verify(x => x.GetOrCreateAsync<List<LocalizationLabelResult>>(
                    It.IsAny<string>(),
                    It.IsAny<Func<CancellationToken, ValueTask<List<LocalizationLabelResult>?>>>(),
                    null,
                    null,
                    It.IsAny<CancellationToken>()
                ), Times.Once);
        }
        [Fact]
        public async Task GetLanguagesCacheAsync_ShouldReturnFromCache_WhenAvailable()
        {
            // Arrange
            var cachedData = new List<LanguageResult>
    {
        new LanguageResult { LanguageId = 1, Name = "Cached Language" }
    };

            // Mocking cache service to return cached data
            _mockCacheService.Setup(x => x.GetOrCreateAsync<List<LanguageResult>>(
                    It.IsAny<string>(),
                    It.IsAny<Func<CancellationToken, ValueTask<List<LanguageResult>?>>>(),
                    null,
                    null,
                    It.IsAny<CancellationToken>()
                ))
                .ReturnsAsync(cachedData);

            // Act
            var result = await _localizationService.GetLanguagesCacheAsync();

            // Assert
            result.Should().BeEquivalentTo(cachedData);
        }
        [Fact]
        public void GetLocalizationCache_ShouldReturnFromCache()
        {
            // Arrange
            var cachedData = new List<LocalizationLabelResult>
    {
        new LocalizationLabelResult { LocalizationLabelId = 1, Code = "SYNC_CACHE" }
    };

            // Mocking cache service to return cached data
            _mockCacheService.Setup(x => x.GetOrCreateAsync<List<LocalizationLabelResult>>(
                    It.IsAny<string>(),
                    It.IsAny<Func<CancellationToken, ValueTask<List<LocalizationLabelResult>?>>>(),
                    null,
                    null,
                    It.IsAny<CancellationToken>()
                ))
                .ReturnsAsync(cachedData);

            // Act
            var result = _localizationService.GetLocalizationCache();

            // Assert
            result.Should().BeEquivalentTo(cachedData);
        }

    }
}