using Crosslog.Crossdesk360.API.Controllers;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Command;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Query;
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
    public class ReturnControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly ReturnController _controller;

        public ReturnControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new ReturnController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetOrderReturn_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var query = new GetOrderReturnQuery { ReturnNumber = "12345" };
            var result = Result.Success(new { OrderNumber = "12345", ReturnStatus = "Pending" });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetOrderReturnQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetOrderReturn(query);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task GetCustomerOrders_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var query = new GetCustomerOrderQuery { CustomerName = "test" };
            var result = Result.Success(new { CustomerId = 1, Orders = new[] { "Order1", "Order2" } });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetCustomerOrderQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetCustomerOrders(query);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task GetOrderReturnMotive_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var result = Result.Success(new { Motive = "Damaged" });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetOrderReturnMotiveQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetOrderReturnMotive();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task GetOrderReturnQuality_ShouldReturnOkResult_WhenQueryIsValid()
        {
            // Arrange
            var result = Result.Success(new { Quality = "Good" });
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetOrderReturnQualityQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GetOrderReturnQuality();

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task UpdateOrderReturn_ShouldReturnOkResult_WhenCommandIsValid()
        {
            // Arrange
            var command = new UpdateOrderReturnCommand { OrderReturnId = 1};
            var result = Result.Success(true);
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.UpdateOrderReturn(command);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task GenerateCustomerReturn_ShouldReturnOkResult_WhenCommandIsValid()
        {
            // Arrange
            var command = new GenerateCustomerReturnCommand { OrderReturnId = 1 };
            var result = Result.Success("Return Generated Successfully");
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.GenerateCustomerReturn(command);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task ValidateOrderReturn_ShouldReturnOkResult_WhenCommandIsValid()
        {
            // Arrange
            var command = new ValidateOrderReturnCommand { OrderReturnId = 1 };
            var result = Result.Success(true);
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.ValidateOrderReturn(command);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task DecreaseQuantity_ShouldReturnOkResult_WhenCommandIsValid()
        {
            // Arrange
            var command = new DecreaseQuantityCommand { OrderReturnId = 1, OrderNumber = "abc" };
            var result = Result.Success("Quantity Decreased");
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.DecreaseQuantity(command);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task CreateEnsemble_ShouldReturnOkResult_WhenCommandIsValid()
        {
            // Arrange
            var command = new CreateEnsembleCommand { ProductCode = "1223", ReturnNumber = "ABDB" };
            var result = Result.Success("Ensemble Created");
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.CreateEnsemble(command);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }

        [Fact]
        public async Task ValidateRetour_ShouldReturnOkResult_WhenCommandIsValid()
        {
            // Arrange
            var command = new ValidateRetourCommand { Login = "CLIENT" };
            var result = Result.Success("Retour Validated");
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);

            // Act
            var actionResult = await _controller.ValidateRetour(command);

            // Assert
            actionResult.Should().BeOfType<ObjectResult>().Which.Value.Should().BeEquivalentTo(result);
        }
    }
}
