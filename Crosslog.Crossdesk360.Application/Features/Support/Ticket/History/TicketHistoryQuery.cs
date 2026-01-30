using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Support.Ticket.History
{
    public class TicketHistoryQuery : IRequest<Result>
    {
        public int TicketId { get; set; }
    }
}