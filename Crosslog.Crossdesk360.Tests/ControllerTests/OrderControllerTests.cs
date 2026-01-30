using Crosslog.Crossdesk360.API.Controllers;
using Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Domain.Results;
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
    public class OrderControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly OrderController _controller;

        public OrderControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new OrderController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetOrders_ShouldReturnOkResultWithOrders_WhenQueryIsValid()
        {
            // Arrange
            var query = new GetOrdersQuery();
            var result = Result.Success(new List<GetOrdersResult> { new GetOrdersResult { OrderId = 1, OrderNumber = "12345" } });
            _mediatorMock.Setup(m => m.Send(query, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetOrders(query);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task GetCustomerOrder_ShouldReturnOkResultWithOrder_WhenOrderExists()
        {
            // Arrange
            var query = new GetByOrderNumberQuery { OrderNumber = "12345" };
            var result = Result.Success(new CustomerOrderResult { OrderId = 1, OrderNumber = "12345" });
            _mediatorMock.Setup(m => m.Send(query, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetCustomerOrder(query);

            // Assert
            actionResult.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }
    }
}
