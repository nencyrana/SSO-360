using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Localization.Delete;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.LocalizationHandlerTests
{
    public class DeleteLocalizationHandlerTests
    {
        private readonly Mock<ILocalizationService> _localizationServiceMock;
        private readonly Mock<IMessageService> _messageServiceMock;
        private readonly Mock<ILogger<DeleteLocalizationHandler>> _loggerMock;
        private readonly DeleteLocalizationHandler _handler;

        public DeleteLocalizationHandlerTests()
        {
            _localizationServiceMock = new Mock<ILocalizationService>();
            _messageServiceMock = new Mock<IMessageService>();
            _loggerMock = new Mock<ILogger<DeleteLocalizationHandler>>();
            _handler = new DeleteLocalizationHandler(
                _localizationServiceMock.Object,
                _loggerMock.Object,
                _messageServiceMock.Object
            );
        }
        [Fact]
        public async Task Handle_DeleteLocalization_SuccessResult()
        {
            // Arrange
            var command = new DeleteLocalizationCommand
            {
                LocalizationLabelId = 1 // The ID of the localization to delete
            };

            var successMessage = "Localization deleted successfully";

            // Mock the service methods
            _localizationServiceMock
                .Setup(s => s.DeleteLocalizationAsync(command.LocalizationLabelId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);  // Simulate successful deletion by returning true

            _messageServiceMock
                .Setup(m => m.GetSuccessMessage(SuccessResult.LocalizationDeleted))
                .ReturnsAsync(successMessage);  // Mock the success message

            var expectedResult = Result.Success(successMessage);  // The expected result

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Message.Should().Be(successMessage);  // Assert that the Message is the expected success message
            result.Data.Should().BeNull();  // Assert that Data is null, as no data is expected to be returned in this case
        }

    }
}
