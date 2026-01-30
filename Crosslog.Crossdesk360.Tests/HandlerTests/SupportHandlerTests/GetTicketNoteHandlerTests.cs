using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Support.Ticket.Note.Get;
using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.Extensions.Logging;
using Moq;

namespace Crosslog.Crossdesk360.Tests.HandlerTests.SupportHandlerTests
{
    public class GetTicketNoteHandlerTests
    {
        private readonly Mock<ITicketService> _ticketServiceMock;
        private readonly Mock<ILogger<GetTicketNoteHandler>> _loggerMock;
        private readonly GetTicketNoteHandler _handler;

        public GetTicketNoteHandlerTests()
        {
            _ticketServiceMock = new Mock<ITicketService>();
            _loggerMock = new Mock<ILogger<GetTicketNoteHandler>>();
            _handler = new GetTicketNoteHandler(_ticketServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenServiceReturnsResult()
        {
            // Arrange
            var query = new GetTicketNoteQuery { TicketId = 42 };
            var expectedResult = Result.Success("Sample Note Data");

            _ticketServiceMock
                .Setup(s => s.GetTicketNoteAsync(query.TicketId, It.IsAny<CancellationToken>()))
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
            var query = new GetTicketNoteQuery { TicketId = 42 };
            var exceptionMessage = "Database failure";

            _ticketServiceMock
                .Setup(s => s.GetTicketNoteAsync(query.TicketId, It.IsAny<CancellationToken>()))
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
