using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Menus.GetIcons;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.MenuHandlerTests
{
    public class GetMenuIconsHandlerTests
    {
        private readonly Mock<IMenuService> _menuServiceMock;
        private readonly Mock<ILogger<GetMenuIconsHandler>> _loggerMock;
        private readonly GetMenuIconsHandler _handler;

        public GetMenuIconsHandlerTests()
        {
            _menuServiceMock = new Mock<IMenuService>();
            _loggerMock = new Mock<ILogger<GetMenuIconsHandler>>();
            _handler = new GetMenuIconsHandler(_menuServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccessResult_WhenIconsAreAvailable()
        {
            // Arrange
            var query = new GetMenuIconsQuery();
            var iconsList = new List<GetMenuIconsResult>
            {
                new GetMenuIconsResult { MenuIconId = 1, Name = "Dashboard", Value = "icon-dashboard" },
                new GetMenuIconsResult { MenuIconId = 2, Name = "Settings", Value = "icon-settings" }
            };

            _menuServiceMock
                .Setup(s => s.GetMenuIconsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(iconsList);

            var expectedResult = Result.Success(iconsList);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResult);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureResult_WhenExceptionIsThrown()
        {
            // Arrange
            var query = new GetMenuIconsQuery();
            var exceptionMessage = "Something went wrong";

            _menuServiceMock
                .Setup(s => s.GetMenuIconsAsync(It.IsAny<CancellationToken>()))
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
