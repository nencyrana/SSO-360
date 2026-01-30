using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Support.Ticket.Note.Get
{
    public class GetTicketNoteQuery : IRequest<Result>
    {
        public int TicketId { get; set; }
    }
}
