using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Support.Ticket.View
{
    public class ViewTicketQuery : IRequest<Result>
    {
        public int Id { get; set; }
    }
}
