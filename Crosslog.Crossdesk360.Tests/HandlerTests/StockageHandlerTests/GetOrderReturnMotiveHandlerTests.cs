using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Handler;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Query;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Microsoft.Extensions.Logging;
using Moq;
namespace Crosslog.Crossdesk360.Tests.HandlerTests.StockageHandlerTests
{
    public class GetOrderReturnMotiveHandlerTests
    {
        private readonly Mock<IReturnService> _returnServiceMock;
        private readonly Mock<ILogger<GetOrderReturnMotiveHandler>> _loggerMock;
        private readonly GetOrderReturnMotiveHandler _handler;

        public GetOrderReturnMotiveHandlerTests()
        {
            _returnServiceMock = new Mock<IReturnService>();
            _loggerMock = new Mock<ILogger<GetOrderReturnMotiveHandler>>();
            _handler = new GetOrderReturnMotiveHandler(_returnServiceMock.Object, _loggerMock.Object);
            TestHttpContextHelper.SetCustomerIdHeader(123);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsData()
        {
            // Arrange
            TestHttpContextHelper.SetCustomerIdHeader(123);
            var query = new GetOrderReturnMotiveQuery();
            var expectedData = new List<OrderReturnMotiveResult>
        {
            new OrderReturnMotiveResult { OrderReturnMotiveId = 1, Code = "Damaged" },
            new OrderReturnMotiveResult { OrderReturnMotiveId = 2, Code = "Incorrect Item" }
        };

            _returnServiceMock
                .Setup(service => service.GetOrderReturnMotiveAsync(101, false, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            var data = Assert.IsAssignableFrom<IEnumerable<OrderReturnMotiveResult>>(result.Data);
           
        }
        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenExceptionThrown()
        {
            // Arrange
            TestHttpContextHelper.SetCustomerIdHeader(123); // This sets the expected customerId
            var query = new GetOrderReturnMotiveQuery();

            _returnServiceMock
                .Setup(service => service.GetOrderReturnMotiveAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Unexpected failure"));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("error", result.Error.Code);
            Assert.Equal("Unexpected failure", result.Error.Description);
        }
    }
}