using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.MenuHandlerTests
{
    public class GetMenusHandlerTests
    {
        private readonly Mock<IMenuService> _menuServiceMock;
        private readonly Mock<ILogger<GetMenusHandler>> _loggerMock;
        private readonly GetMenusHandler _handler;

        public GetMenusHandlerTests()
        {
            _menuServiceMock = new Mock<IMenuService>();
            _loggerMock = new Mock<ILogger<GetMenusHandler>>();
            _handler = new GetMenusHandler(_menuServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_GetMenus_SuccessResult()
        {
            // Arrange
            var query = new GetMenusQuery();
            var menuData = new List<MenuResult>
            {
                new MenuResult { MenuId = 1, Text = "Dashboard", Path = "/dashboard", AppId = 1 },
                new MenuResult { MenuId = 2, Text = "Reports", Path = "/reports", AppId = 2 }
            };

            var successResult = Result.Success(menuData);

            _menuServiceMock
                .Setup(s => s.GetMenusByRoleAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(successResult);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(successResult);
        }

        [Fact]
        public async Task Handle_GetMenus_ExceptionThrown_ReturnsFailure()
        {
            // Arrange
            var query = new GetMenusQuery();
            var exceptionMessage = "Database unavailable";

            _menuServiceMock
                .Setup(s => s.GetMenusByRoleAsync(It.IsAny<CancellationToken>()))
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
