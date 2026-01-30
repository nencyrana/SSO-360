using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Support.Ticket.Note.Get
{
    public class GetTicketNoteHandler(ITicketService ticketService, IHelperService helperService, ILogger<GetTicketNoteHandler> logger) : IRequestHandler<GetTicketNoteQuery, Result>
    {
        public async Task<Result> Handle(GetTicketNoteQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await ticketService.GetTicketNoteAsync(request.TicketId, cancellationToken);
            }, logger);
        }
    }
}
