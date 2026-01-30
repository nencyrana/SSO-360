using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.OrderHandlerTests
{
    public class GetByOrderNumberHandlerTests
    {
        private readonly Mock<ILogger<GetByOrderNumberHandler>> _loggerMock;
        private readonly Mock<IOrderService> _orderServiceMock;
        private readonly GetByOrderNumberHandler _handler;

        public GetByOrderNumberHandlerTests()
        {
            _loggerMock = new Mock<ILogger<GetByOrderNumberHandler>>();
            _orderServiceMock = new Mock<IOrderService>();
            _handler = new GetByOrderNumberHandler(_loggerMock.Object, _orderServiceMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenOrderIsFound()
        {
            // Arrange
            var query = new GetByOrderNumberQuery { OrderNumber = "ORD123" };
            var expectedResult = Result.Success(new { OrderNumber = "ORD123", CustomerName = "John Doe" });

            _orderServiceMock
     .Setup(s => s.GetCustomerOrderAsync(query, false, It.IsAny<CancellationToken>()))
     .ReturnsAsync(expectedResult);


            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsSuccess.Should().BeTrue();
            result.Should().BeEquivalentTo(expectedResult);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenExceptionIsThrown()
        {
            // Arrange
            var query = new GetByOrderNumberQuery { OrderNumber = "ORD123" };
            var exceptionMessage = "Database error";

            _orderServiceMock
                .Setup(s => s.GetCustomerOrderAsync(query, false, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(exceptionMessage));

            var expectedResult = Result.Failure(ClientErrors.InternalServerError(exceptionMessage));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsSuccess.Should().BeFalse();
            result.Should().BeEquivalentTo(expectedResult);
        }
    }
}
