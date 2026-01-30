using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.OrderHandlerTests
{
    public class GetOrdersHandlerTests
    {
        private readonly Mock<IOrderService> _orderServiceMock;
        private readonly Mock<ILogger<GetOrdersHandler>> _loggerMock;
        private readonly Mock<IMessageService> _messageServiceMock;
        private readonly GetOrdersHandler _handler;

        public GetOrdersHandlerTests()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _loggerMock = new Mock<ILogger<GetOrdersHandler>>();
            _messageServiceMock = new Mock<IMessageService>();
            _handler = new GetOrdersHandler(_orderServiceMock.Object, _loggerMock.Object, _messageServiceMock.Object);
        }

        [Fact]
        public async Task Handle_GetOrders_SuccessResult()
        {
            // Arrange
            var query = new GetOrdersQuery
            {
                CarrierCode = "UPS",
                OrderNumber = "ORD123"
            };

            var orders = new List<GetOrdersResult>
            {
                new GetOrdersResult { OrderNumber = "ORD123", OrderId = 123 }
            };

            _orderServiceMock
                .Setup(s => s.GetOrders(query, It.IsAny<CancellationToken>()))
                .ReturnsAsync(orders);

            var expectedResult = Result.Success(orders);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsSuccess.Should().BeTrue();
            result.Data.Should().BeEquivalentTo(orders);
        }

        [Fact]
        public async Task Handle_GetOrders_Exception_ReturnsFailure()
        {
            // Arrange
            var query = new GetOrdersQuery
            {
                CarrierCode = "UPS"
            };

            var exceptionMessage = "Something went wrong";

            _orderServiceMock
                .Setup(s => s.GetOrders(query, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error.Description.Should().Be(exceptionMessage);
        }
    }
}
