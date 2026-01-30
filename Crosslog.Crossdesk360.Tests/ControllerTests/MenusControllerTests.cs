using Crosslog.Crossdesk360.API.Controllers;
using Crosslog.Crossdesk360.Application.Features.Menus.Add;
using Crosslog.Crossdesk360.Application.Features.Menus.Delete;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using Crosslog.Crossdesk360.Application.Features.Menus.GetById;
using Crosslog.Crossdesk360.Application.Features.Menus.GetIcons;
using Crosslog.Crossdesk360.Application.Features.Menus.Update;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.ControllerTests
{
    public class MenusControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly MenusController _controller;

        public MenusControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new MenusController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetMenusByRole_ShouldReturnOkResultWithMenus_WhenCalled()
        {
            // Arrange
            var result = Result.Success(new List<MenuResult> { new MenuResult { MenuId = 1, Text = "Test Menu" } });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetMenusQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetMenusByRole();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task AddMenu_ShouldReturnOkResult_WhenCommandIsValid()
        {
            // Arrange
            var command = new AddMenuCommand { ParentId = 1, AppId = 1, Path = "test/abc" };
            var result = Result.Success("Menu added successfully");
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.AddMenu(command);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task UpdateMenu_ShouldReturnOkResult_WhenUpdateIsSuccessful()
        {
            // Arrange
            var command = new UpdateMenuCommand { MenuId = 1, Path = "test/abc", ParentId = 1 };
            var result = Result.Success(true);
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.UpdateMenu(command);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task GetMenuById_ShouldReturnOkResult_WhenMenuExists()
        {
            // Arrange
            var id = 1;
            var result = Result.Success(new MenuResult { MenuId = id, Text = "Existing Menu" });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetMenuByIdQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetMenuById(id);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task DeleteMenu_ShouldReturnOkResult_WhenDeleteIsSuccessful()
        {
            // Arrange
            var id = 1;
            var result = Result.Success(true);
            _mediatorMock.Setup(m => m.Send(It.IsAny<DeleteMenuCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.DeleteMenu(id);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task GetMenuIcons_ShouldReturnOkResultWithIcons_WhenCalled()
        {
            // Arrange
            var result = Result.Success(new List<GetMenuIconsResult> {
            new GetMenuIconsResult
            {
                MenuIconId = 1,
                Name="Icon1"
            },
            new GetMenuIconsResult
            {
                MenuIconId = 2,
                Name="Icon2"
            }
            });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetMenuIconsQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetMenuIcons();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }
    }
}
