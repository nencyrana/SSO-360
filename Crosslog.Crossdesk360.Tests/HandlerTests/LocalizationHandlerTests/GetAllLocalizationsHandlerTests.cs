using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Localization.Get;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.LocalizationHandlerTests
{
    public class GetAllLocalizationsHandlerTests
    {
        private readonly Mock<ILocalizationService> _localizationServiceMock;
        private readonly Mock<ILogger<GetAllLocalizationsHandler>> _loggerMock;
        private readonly GetAllLocalizationsHandler _handler;

        public GetAllLocalizationsHandlerTests()
        {
            _localizationServiceMock = new Mock<ILocalizationService>();
            _loggerMock = new Mock<ILogger<GetAllLocalizationsHandler>>();
            _handler = new GetAllLocalizationsHandler(_localizationServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccessResult_WhenLocalizationsExist()
        {
            // Arrange
            var localizationResults = new List<Domain.Results.LocalizationLabelResult>
            {
                new Domain.Results.LocalizationLabelResult { LocalizationLabelId = 1, Code = "Label1" },
                new Domain.Results.LocalizationLabelResult { LocalizationLabelId = 2, Code = "Label2" }
            };

            // Mock the localization service to return some data
            _localizationServiceMock
                .Setup(s => s.GetLocalizationCacheAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(localizationResults);

            // The expected result from the handler
            var expectedResult = Result.Success(localizationResults);

            // Act
            var result = await _handler.Handle(new GetAllLocalizationsQuery(), CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsSuccess.Should().BeTrue();
            result.Data.Should().BeEquivalentTo(localizationResults); // Verifying the data is returned as expected
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureResult_WhenExceptionOccurs()
        {
            // Arrange
            var exceptionMessage = "Some error occurred";

            // Mock the localization service to throw an exception
            _localizationServiceMock
                .Setup(s => s.GetLocalizationCacheAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Expected failure result
            var expectedError = ClientErrors.InternalServerError(exceptionMessage);
            var expectedResult = Result.Failure(expectedError);

            // Act
            var result = await _handler.Handle(new GetAllLocalizationsQuery(), CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsFailure.Should().BeTrue();
            result.Error.Should().BeEquivalentTo(expectedError); // Verifying the error is returned as expected
        }
    }
}
