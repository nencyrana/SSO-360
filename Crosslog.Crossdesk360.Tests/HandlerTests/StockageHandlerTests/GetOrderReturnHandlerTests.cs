using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Handler;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Query;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Crosslog.Crossdesk360.Tests;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.StockageHandlerTests
{
    public class GetOrderReturnHandlerTests
    {
        private readonly Mock<IReturnService> _returnServiceMock;
        private readonly Mock<ILogger<GetOrderReturnMotiveHandler>> _loggerMock;
        private readonly GetOrderReturnHandler _handler;

        public GetOrderReturnHandlerTests()
        {
            _returnServiceMock = new Mock<IReturnService>();
            _loggerMock = new Mock<ILogger<GetOrderReturnMotiveHandler>>();
            _handler = new GetOrderReturnHandler(_returnServiceMock.Object, _loggerMock.Object);

            TestHttpContextHelper.SetCustomerIdHeader(255); // Default test customer ID
        }

        

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsResult()
        {
            // Arrange
            TestHttpContextHelper.SetCustomerIdHeader(123); // specific to this test
            var query = new GetOrderReturnQuery { ReturnNumber = "RET123" };
            var expectedResult = Result.Success(new { OrderReturnId = 1 });

            _returnServiceMock
                .Setup(s => s.GetOrderReturnAsync(query.ReturnNumber, 123, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenExceptionThrown()
        {
            // Arrange
            TestHttpContextHelper.SetCustomerIdHeader(123); // specific to this test
            var query = new GetOrderReturnQuery { ReturnNumber = "RET123" };

            _returnServiceMock
                .Setup(s => s.GetOrderReturnAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("error", result.Error.Code);
            Assert.Equal("Database error", result.Error.Description);
        }
    }
}
