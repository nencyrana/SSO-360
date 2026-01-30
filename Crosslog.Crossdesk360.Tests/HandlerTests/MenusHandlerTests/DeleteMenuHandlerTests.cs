using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Menus.Delete;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.MenuHandlerTests
{
    public class DeleteMenuHandlerTests
    {
        private readonly Mock<IMenuService> _menuServiceMock;
        private readonly Mock<IMessageService> _messageServiceMock;
        private readonly Mock<ILogger<DeleteMenuHandler>> _loggerMock;
        private readonly DeleteMenuHandler _handler;

        public DeleteMenuHandlerTests()
        {
            _menuServiceMock = new Mock<IMenuService>();
            _messageServiceMock = new Mock<IMessageService>();
            _loggerMock = new Mock<ILogger<DeleteMenuHandler>>();
            _handler = new DeleteMenuHandler(_menuServiceMock.Object, _messageServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_DeleteMenu_SuccessResult()
        {
            // Arrange
            var command = new DeleteMenuCommand { MenuId = 1 };

            _menuServiceMock
                .Setup(s => s.DeleteMenuAsync(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var successMessage = "Menu deleted successfully";

            _messageServiceMock
                .Setup(s => s.GetSuccessMessage(SuccessResult.MenuDeleted))
                .ReturnsAsync(successMessage);

            var expectedResult = Result.Success(message: successMessage, data: true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResult);
        }


        [Fact]
        public async Task Handle_DeleteMenu_FailureResult_WhenDeleteFails()
        {
            // Arrange
            var command = new DeleteMenuCommand { MenuId = 1 };

            _menuServiceMock
                .Setup(s => s.DeleteMenuAsync(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var errorMessage = new Error("40341", "Unable to delete menu", (int)HttpStatusCode.Forbidden);

            _messageServiceMock
                .Setup(s => s.GetErrorMessage(ClientErrors.UnableDeleteMenu))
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
