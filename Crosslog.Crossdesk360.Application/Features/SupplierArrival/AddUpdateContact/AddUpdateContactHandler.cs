using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddUpdateContact
{
    public class AddUpdateContactHandler(ISupplierArrivalService supplierArrivalService,
        IHelperService helperService,
        ILogger<AddUpdateContactHandler> logger)
        : IRequestHandler<AddUpdateContactCommand, Result>
    {
        public async Task<Result> Handle(AddUpdateContactCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await supplierArrivalService.AddUpdateContactAsync(command, cancellationToken);
            }, logger);
        }
    }
}
