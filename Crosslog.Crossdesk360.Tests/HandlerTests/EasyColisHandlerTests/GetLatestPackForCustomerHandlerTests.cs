using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.EasyColis;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.EasyColisHandlerTests
{
    public class GetLatestPackForCustomerHandlerTests
    {
        private readonly Mock<IEasyColisService> _easyColisServiceMock;
        private readonly Mock<ILogger<GetLatestPackForCustomerHandler>> _loggerMock;
        private readonly GetLatestPackForCustomerHandler _handler;

        public GetLatestPackForCustomerHandlerTests()
        {
            _easyColisServiceMock = new Mock<IEasyColisService>();
            _loggerMock = new Mock<ILogger<GetLatestPackForCustomerHandler>>();
            _handler = new GetLatestPackForCustomerHandler(_easyColisServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsResult()
        {
            // Arrange
            var query = new GetLatestPackForCustomerQuery();
            var expectedData = new List<GetLatestPackForCustomerResult>
            {
                new GetLatestPackForCustomerResult { PackNumber = "P123", OrderNumber = "Sample pack" }
            };

            _easyColisServiceMock
                .Setup(service => service.GetLatestPackForCustomerAsync(query, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedData, result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenExceptionThrown()
        {
            // Arrange
            var query = new GetLatestPackForCustomerQuery();
            var errorMessage = "Database error";

            _easyColisServiceMock
                .Setup(service => service.GetLatestPackForCustomerAsync(query, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception(errorMessage));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("50020", result.Error.Code);
            Assert.Contains(errorMessage, result.Error.Description);
        }
    }
}
