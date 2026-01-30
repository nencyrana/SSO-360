using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddSupplierArrivalCommunication
{
    public class AddSupplierArrivalCommunicationHandler(ISupplierArrivalService supplierArrivalService, ILogger<AddSupplierArrivalCommunicationHandler> logger, IHelperService helperService) : IRequestHandler<AddSupplierArrivalCommunicationCommand, Result>
    {
        public async Task<Result> Handle(AddSupplierArrivalCommunicationCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await supplierArrivalService.AddSupplierArrivalCommunicationAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
