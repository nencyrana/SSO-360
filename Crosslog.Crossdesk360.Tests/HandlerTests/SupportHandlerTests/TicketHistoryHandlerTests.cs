using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Support.Ticket.History;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.SupportHandlerTests
{
    public class TicketHistoryHandlerTests
    {
        private readonly Mock<ITicketService> _ticketServiceMock;
        private readonly Mock<ILogger<TicketHistoryHandler>> _loggerMock;
        private readonly TicketHistoryHandler _handler;

        public TicketHistoryHandlerTests()
        {
            _ticketServiceMock = new Mock<ITicketService>();
            _loggerMock = new Mock<ILogger<TicketHistoryHandler>>();
            _handler = new TicketHistoryHandler(_ticketServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsData()
        {
            // Arrange
            var query = new TicketHistoryQuery
            {
                TicketId = 1
            };
            var ticketHistory = new List<TicketAssignmentHistoryResult>
            {
                new TicketAssignmentHistoryResult { TicketId = 1, UserName = "Agent1", CreatedAt = DateTime.UtcNow }
            };

            _ticketServiceMock
                .Setup(s => s.TicketAssignmentHistoryAsync(query, It.IsAny<CancellationToken>()))
                .ReturnsAsync(ticketHistory);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(ticketHistory, result.Data);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailure_WhenServiceThrowsException()
        {
            // Arrange
            var query = new TicketHistoryQuery();
            var exceptionMessage = "Something went wrong";

            _ticketServiceMock
                .Setup(s => s.TicketAssignmentHistoryAsync(query, It.IsAny<CancellationToken>()))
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
