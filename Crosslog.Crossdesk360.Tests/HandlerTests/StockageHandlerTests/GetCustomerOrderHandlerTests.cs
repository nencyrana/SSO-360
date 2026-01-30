using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Handler;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Query;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.StockageHandlerTests
{
    public class GetCustomerOrderHandlerTests
    {
        private readonly Mock<IReturnService> _returnServiceMock;
        private readonly Mock<ILogger<GetCustomerOrderHandler>> _loggerMock;
        private readonly GetCustomerOrderHandler _handler;

        public GetCustomerOrderHandlerTests()
        {
            _returnServiceMock = new Mock<IReturnService>();
            _loggerMock = new Mock<ILogger<GetCustomerOrderHandler>>();
            _handler = new GetCustomerOrderHandler(_returnServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsData()
        {
            // Arrange
            TestHttpContextHelper.SetCustomerIdHeader(255);
            var query = new GetCustomerOrderQuery();
            var expectedData = new List<RetourRechercheResult>
        {
            new RetourRechercheResult { OrderNumber = "ORD001" },
            new RetourRechercheResult { OrderNumber = "ORD002" }
        };

            _returnServiceMock
                .Setup(service => service.GetCustomerOrderAsync(query, 123, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.IsAssignableFrom<IEnumerable<RetourRechercheResult>>(result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenExceptionIsThrown()
        {
            // Arrange
            TestHttpContextHelper.SetCustomerIdHeader(255);
            var query = new GetCustomerOrderQuery();

            _returnServiceMock
                .Setup(service => service.GetCustomerOrderAsync(query, 255, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("SQL execution failed"));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.NotNull(result.Error);
            Assert.Equal("error", result.Error.Code);
            Assert.Equal("SQL execution failed", result.Error.Description);
        }
    }
}