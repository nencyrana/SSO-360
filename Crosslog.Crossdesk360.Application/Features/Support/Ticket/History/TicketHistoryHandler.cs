using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Support.Ticket.History
{
    public class TicketHistoryHandler(ITicketService ticketService,IHelperService helperService ,ILogger<TicketHistoryHandler> logger) : IRequestHandler<TicketHistoryQuery, Result>
    {
        public async Task<Result> Handle(TicketHistoryQuery command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<TicketAssignmentHistoryResult> ticketHistoryData = await ticketService.TicketAssignmentHistoryAsync(command, cancellationToken);
                return Result.Success(ticketHistoryData);
            }, logger);
        }
    }
}
