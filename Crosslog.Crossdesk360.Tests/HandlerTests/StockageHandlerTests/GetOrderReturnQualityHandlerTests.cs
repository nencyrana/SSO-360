using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Handler;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Query;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.StockageHandlerTests
{
    public class GetOrderReturnQualityHandlerTests
    {
        private readonly Mock<IReturnService> _returnServiceMock;
        private readonly Mock<ILogger<GetOrderReturnQualityHandler>> _loggerMock;
        private readonly GetOrderReturnQualityHandler _handler;

        public GetOrderReturnQualityHandlerTests()
        {
            _returnServiceMock = new Mock<IReturnService>();
            _loggerMock = new Mock<ILogger<GetOrderReturnQualityHandler>>();
            _handler = new GetOrderReturnQualityHandler(_returnServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccessResult_WhenServiceReturnsData()
        {
            // Arrange
            TestHttpContextHelper.SetCustomerIdHeader(123);
            int expectedCustomerId = 123;
            var query = new GetOrderReturnQualityQuery();

            var expectedResponse = new List<OrderReturnProductQualityResult>
        {
            new OrderReturnProductQualityResult { OrderReturnProductQualityId = 123, Code = "Good" }
        };

            _returnServiceMock
                .Setup(service => service.GetOrderReturnQualityAsync(expectedCustomerId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.IsAssignableFrom<IEnumerable<OrderReturnProductQualityResult>>(result.Data);
            var data = result.Data as IEnumerable<OrderReturnProductQualityResult>;
            Assert.Single(data);
            Assert.Equal("Good", data.First().Code);
        }
        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenServiceThrowsException()
        {
            // Arrange
            TestHttpContextHelper.SetCustomerIdHeader(123);
            var query = new GetOrderReturnQualityQuery();
            var exceptionMessage = "Service is unavailable";

            _returnServiceMock
                .Setup(service => service.GetOrderReturnQualityAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("error", result.Error.Code);
            Assert.Equal(exceptionMessage, result.Error.Description);
        }

    }
}
