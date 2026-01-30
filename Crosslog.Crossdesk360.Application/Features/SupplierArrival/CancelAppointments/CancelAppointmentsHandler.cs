using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.CancelAppointments
{
    public class CancelAppointmentsHandler(ISupplierArrivalService supplierArrivalService, IHelperService helperService, ILogger<CancelAppointmentsHandler> logger)
    : IRequestHandler<CancelAppointmentsCommand, Result>
    {
        public async Task<Result> Handle(CancelAppointmentsCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await supplierArrivalService.CancelAppointmentsAsync(request, cancellationToken);
                return Result.Success();
            },logger);
        }
    }
}
