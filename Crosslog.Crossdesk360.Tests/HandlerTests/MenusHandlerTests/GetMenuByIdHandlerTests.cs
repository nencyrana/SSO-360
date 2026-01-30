using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Menus.GetById;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.MenuHandlerTests
{
    public class GetMenuByIdHandlerTests
    {
        private readonly Mock<IMenuService> _menuServiceMock;
        private readonly Mock<IMessageService> _messageServiceMock;
        private readonly Mock<ILogger<GetMenuByIdHandler>> _loggerMock;
        private readonly GetMenuByIdHandler _handler;

        public GetMenuByIdHandlerTests()
        {
            _menuServiceMock = new Mock<IMenuService>();
            _messageServiceMock = new Mock<IMessageService>();
            _loggerMock = new Mock<ILogger<GetMenuByIdHandler>>();
            _handler = new GetMenuByIdHandler(_menuServiceMock.Object, _messageServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_GetMenuById_SuccessResult()
        {
            // Arrange
            var query = new GetMenuByIdQuery { MenuId = 1 };

            var expectedMenu = new GetMenuByIdResult
            {
                MenuId = 1,
                ParentId = null,
                ApplicationId = 2,
                Path = "/dashboard",
                IconId = 3,
                Order = 1,
                LocalizationLabelId = 101
            };

            _menuServiceMock
                .Setup(s => s.GetMenuByIdAsync(query, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedMenu);

            var expectedResult = Result.Success(expectedMenu);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResult);
        }

        [Fact]
        public async Task Handle_GetMenuById_ExceptionThrown_ReturnsFailure()
        {
            // Arrange
            var query = new GetMenuByIdQuery { MenuId = 999 };
            var exceptionMessage = "Database error";

            _menuServiceMock
                .Setup(s => s.GetMenuByIdAsync(query, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(exceptionMessage));

            var expectedFailure = Result.Failure(ClientErrors.InternalServerError(exceptionMessage));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedFailure);
        }
    }
}
