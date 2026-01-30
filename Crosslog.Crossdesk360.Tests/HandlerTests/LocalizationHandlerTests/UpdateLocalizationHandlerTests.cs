using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Localization.Update;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.LocalizationHandlerTests
{
    public class UpdateLocalizationHandlerTests
    {
        private readonly Mock<ILocalizationService> _localizationServiceMock;
        private readonly Mock<IMessageService> _messageServiceMock;
        private readonly Mock<ILogger<UpdateLocalizationHandler>> _loggerMock;
        private readonly UpdateLocalizationHandler _handler;

        public UpdateLocalizationHandlerTests()
        {
            _localizationServiceMock = new Mock<ILocalizationService>();
            _messageServiceMock = new Mock<IMessageService>();
            _loggerMock = new Mock<ILogger<UpdateLocalizationHandler>>();
            _handler = new UpdateLocalizationHandler(_localizationServiceMock.Object, _loggerMock.Object, _messageServiceMock.Object);
        }
        [Fact]
        public async Task Handle_ShouldReturnSuccessResult_WhenLocalizationUpdated()
        {
            // Arrange
            var command = new UpdateLocalizationCommand
            {
                LocalizationLabelId = 1,
                Code = "UpdatedLabel"
            };

            // Mock the service method to return true, indicating success
            _localizationServiceMock
                .Setup(s => s.UpdateLocalizationAsync(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Mock the success message retrieval
            var successMessage = "Localization updated successfully";
            _messageServiceMock
                .Setup(m => m.GetSuccessMessage(SuccessResult.LocalizationUpdated))
                .ReturnsAsync(successMessage);

            // Expected result
            var expectedResult = Result.Success(successMessage);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Message.Should().Be(successMessage); // Check Message specifically
            result.Data.Should().BeNull();              // Ensure Data is null if it's not set
        }



        [Fact]
        public async Task Handle_ShouldReturnFailureResult_WhenKeyAlreadyExists()
        {
            // Arrange
            var command = new UpdateLocalizationCommand
            {
                LocalizationLabelId = 1,
                Code = "ExistingLabel"
            };

            // Mock the service method to return false, indicating failure
            _localizationServiceMock
                .Setup(s => s.UpdateLocalizationAsync(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Mock the error message retrieval
            var errorMessage = new Error("40350", "This key already exists for the selected application", (int)HttpStatusCode.Forbidden);
            _messageServiceMock
                .Setup(m => m.GetErrorMessage(ClientErrors.KeyAlreadyExists))
                .ReturnsAsync(errorMessage);

            // Expected result
            var expectedResult = Result.Failure(new Error("40350", "This key already exists for the selected application", (int)HttpStatusCode.Forbidden));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResult);  // Deep comparison
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureResult_WhenExceptionOccurs()
        {
            // Arrange
            var command = new UpdateLocalizationCommand
            {
                LocalizationLabelId = 1,
                Code = "UpdatedLabel"
            };

            var exceptionMessage = "Some error occurred";

            // Mock the service method to throw an exception
            _localizationServiceMock
                .Setup(s => s.UpdateLocalizationAsync(command, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Expected failure result
            var expectedFailureResult = Result.Failure(ClientErrors.InternalServerError(exceptionMessage));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedFailureResult);
        }
    }
}
