using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Menus.Add;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Moq;
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.MenuHandlerTests
{
    public class AddMenuHandlerTests
    {
        private readonly Mock<IMenuService> _menuServiceMock;
        private readonly Mock<ILogger<AddMenuHandler>> _loggerMock;
        private readonly Mock<IMessageService> _messageServiceMock;
        private readonly AddMenuHandler _handler;

        public AddMenuHandlerTests()
        {
            _menuServiceMock = new Mock<IMenuService>();
            _loggerMock = new Mock<ILogger<AddMenuHandler>>();
            _messageServiceMock = new Mock<IMessageService>();
            _handler = new AddMenuHandler(_menuServiceMock.Object, _messageServiceMock.Object, _loggerMock.Object);
        }

               [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenMenuAddedSuccessfully()
        {
            // Arrange
            var command = new AddMenuCommand
            {
                ParentId = 0,
                AppId = 1,
                Path = "abc/test"
            };

            var expectedMenuId = 101;

            _menuServiceMock
                .Setup(s => s.AddMenuAsync(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedMenuId);

            var successMessage = "Menu added successfully";
            _messageServiceMock
                .Setup(s => s.GetSuccessMessage(SuccessResult.MenuAdded))
                .ReturnsAsync(successMessage);

            var expectedResult = Result.Success(successMessage, It.IsAny<string?>());

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsSuccess.Should().BeTrue();
            result.Data.Should().Be(expectedMenuId);
            result.Message.Should().BeEquivalentTo(successMessage);
        }
        [Fact]
        public async Task Handle_MenuAlreadyExists_FailureResult()
        {
            // Arrange
            var command = new AddMenuCommand
            {

                ParentId = 0,
                AppId = 1,
                Path = "abc/test"
            };

            _menuServiceMock
                .Setup(s => s.AddMenuAsync(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync((int?)null); // Service returns null (menu already exists)

            var errorMessage = new Error("40340", "Menu already exists", (int)HttpStatusCode.Forbidden);
            _messageServiceMock
                .Setup(s => s.GetErrorMessage(ClientErrors.MenuAlreadyExists))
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
