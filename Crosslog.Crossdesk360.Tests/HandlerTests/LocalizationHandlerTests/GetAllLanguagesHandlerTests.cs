using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Localization.GetLanguage;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.LocalizationHandlerTests
{
    public class GetAllLanguagesHandlerTests
    {
        private readonly Mock<ILocalizationService> _localizationServiceMock;
        private readonly Mock<ILogger<GetAllLanguagesHandler>> _loggerMock;
        private readonly GetAllLanguagesHandler _handler;

        public GetAllLanguagesHandlerTests()
        {
            _localizationServiceMock = new Mock<ILocalizationService>();
            _loggerMock = new Mock<ILogger<GetAllLanguagesHandler>>();
            _handler = new GetAllLanguagesHandler(_localizationServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccessResult_WhenLanguagesAreAvailable()
        {
            // Arrange
            var query = new GetAllLanguagesQuery();
            var languageResults = new List<LanguageResult>
            {
                new LanguageResult { LanguageId = 1, Name = "English" },
                new LanguageResult { LanguageId = 2, Name = "French" }
            };

            // Mock the service method to return a list of languages
            _localizationServiceMock
                .Setup(s => s.GetLanguageAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(languageResults);

            // Expected success result
            var expectedSuccessResult = Result.Success(languageResults);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedSuccessResult);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureResult_WhenExceptionOccurs()
        {
            // Arrange
            var query = new GetAllLanguagesQuery();
            var exceptionMessage = "Some error occurred";

            // Mock the service method to throw an exception
            _localizationServiceMock
                .Setup(s => s.GetLanguageAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Expected failure result
            var expectedFailureResult = Result.Failure(ClientErrors.InternalServerError(exceptionMessage));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedFailureResult);
        }
    }
}
