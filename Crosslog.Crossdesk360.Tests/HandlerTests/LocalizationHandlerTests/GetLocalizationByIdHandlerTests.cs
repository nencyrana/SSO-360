using System;
using System.Threading;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Localization.GetbyId;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.LocalizationHandlerTests
{
    public class GetLocalizationByIdHandlerTests
    {
        private readonly Mock<ILocalizationService> _localizationServiceMock;
        private readonly Mock<IMessageService> _messageServiceMock;
        private readonly Mock<ILogger<GetLocalizationByIdHandler>> _loggerMock;
        private readonly GetLocalizationByIdHandler _handler;

        public GetLocalizationByIdHandlerTests()
        {
            _localizationServiceMock = new Mock<ILocalizationService>();
            _messageServiceMock = new Mock<IMessageService>();
            _loggerMock = new Mock<ILogger<GetLocalizationByIdHandler>>();
            _handler = new GetLocalizationByIdHandler(_localizationServiceMock.Object, _loggerMock.Object, _messageServiceMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccessResult_WhenLocalizationExists()
        {
            // Arrange
            var query = new GetLocalizationByIdQuery { LocalizationLabelId = 1 };
            var expectedResult = new Domain.Results.LocalizationLabelResult { LocalizationLabelId = 1, Code = "TestCode" };

            // Mock the service method to return the expected localization result
            _localizationServiceMock
                .Setup(s => s.GetLocalizationByIdAsync(query.LocalizationLabelId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResult);

            // The expected success result
            var expectedSuccessResult = Result.Success(expectedResult);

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
            var query = new GetLocalizationByIdQuery { LocalizationLabelId = 1 };
            var exceptionMessage = "Some error occurred";

            // Mock the service method to throw an exception
            _localizationServiceMock
                .Setup(s => s.GetLocalizationByIdAsync(query.LocalizationLabelId, It.IsAny<CancellationToken>()))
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
