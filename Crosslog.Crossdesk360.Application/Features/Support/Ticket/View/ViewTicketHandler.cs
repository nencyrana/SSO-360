using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Support.Ticket.View
{
    public class ViewTicketHandler(ITicketService ticketService, IHelperService helperService, ILogger<ViewTicketHandler> logger) : IRequestHandler<ViewTicketQuery, Result>
    {
        public async Task<Result> Handle(ViewTicketQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await ticketService.GetTicketInfoAsync(request.Id, cancellationToken);
            }, logger);
        }
    }
}
