using Crosslog.Crossdesk360.API.Controllers;
using Crosslog.Crossdesk360.Application.Features.Warehouse.GetWarehouse;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Crosslog.Crossdesk360.Tests.ControllerTests
{
    public class WarehouseControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly WarehouseController _controller;

        public WarehouseControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new WarehouseController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetWarehouse_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var result = Result.Success(new WarehouseResult
            {
                Id = 1,
                Name = "Main Warehouse"
            });

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetWarehouseQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetWarehouse();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }
    }
}
