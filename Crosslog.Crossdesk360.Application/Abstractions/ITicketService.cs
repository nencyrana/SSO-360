using Crosslog.Crossdesk360.Application.Features.Support.Ticket.History;
using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ITicketService
    {
        Task<List<TicketAssignmentHistoryResult>> TicketAssignmentHistoryAsync(TicketHistoryQuery command, CancellationToken cancellationToken);
        Task<Result> GetTicketInfoAsync(int id, CancellationToken ctx);
        Task<Result> GetTicketNoteAsync(int ticketId, CancellationToken ctx);
    }
}
