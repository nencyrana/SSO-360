using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Menus.Update;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.MenuHandlerTests
{
    public class UpdateMenuHandlerTests
    {
        private readonly Mock<IMenuService> _menuServiceMock;
        private readonly Mock<IMessageService> _messageServiceMock;
        private readonly Mock<ILogger<UpdateMenuHandler>> _loggerMock;
        private readonly UpdateMenuHandler _handler;

        public UpdateMenuHandlerTests()
        {
            _menuServiceMock = new Mock<IMenuService>();
            _messageServiceMock = new Mock<IMessageService>();
            _loggerMock = new Mock<ILogger<UpdateMenuHandler>>();
            _handler = new UpdateMenuHandler(_menuServiceMock.Object, _messageServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenMenuIsUpdated()
        {
            // Arrange
            var command = new UpdateMenuCommand
            {
                MenuId = 1,
                AppId = 1,
                Path = "new/path"
            };

            _menuServiceMock
                .Setup(s => s.UpdateMenuAsync(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var successMessage = "Menu updated successfully";
            _messageServiceMock
                .Setup(m => m.GetSuccessMessage(SuccessResult.MenuUpdated))
                .ReturnsAsync(successMessage);

            var expectedResult = Result.Success(message: successMessage, data: true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResult);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenMenuAlreadyExists()
        {
            // Arrange
            var command = new UpdateMenuCommand
            {
                MenuId = 1,
                AppId = 1,
                Path = "duplicate/path"
            };

            _menuServiceMock
                .Setup(s => s.UpdateMenuAsync(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var errorMessage = new Error("40340", "Menu already exists", (int)HttpStatusCode.Forbidden);
            _messageServiceMock
                .Setup(m => m.GetErrorMessage(ClientErrors.MenuAlreadyExists))
                .ReturnsAsync(errorMessage);

            var expectedResult = Result.Failure(errorMessage);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResult);
        }
    }
}
