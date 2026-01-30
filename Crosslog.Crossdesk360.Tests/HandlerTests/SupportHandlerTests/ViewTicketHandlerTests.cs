using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Support.Ticket.View;
using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.SupportHandlerTests
{
    public class ViewTicketHandlerTests
    {
        private readonly Mock<ITicketService> _ticketServiceMock;
        private readonly Mock<ILogger<ViewTicketHandler>> _loggerMock;
        private readonly ViewTicketHandler _handler;

        public ViewTicketHandlerTests()
        {
            _ticketServiceMock = new Mock<ITicketService>();
            _loggerMock = new Mock<ILogger<ViewTicketHandler>>();
            _handler = new ViewTicketHandler(_ticketServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsResult()
        {
            // Arrange
            var query = new ViewTicketQuery { Id = 1001 };
            var expectedData = new { TicketId = 1001, Subject = "Test Ticket" };
            var expectedResult = Result.Success(expectedData);

            _ticketServiceMock
                .Setup(service => service.GetTicketInfoAsync(query.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedResult.Data, result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenServiceThrowsException()
        {
            // Arrange
            var query = new ViewTicketQuery { Id = 1002 };
            var exceptionMessage = "Service failure";

            _ticketServiceMock
                .Setup(service => service.GetTicketInfoAsync(query.Id, It.IsAny<CancellationToken>()))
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
