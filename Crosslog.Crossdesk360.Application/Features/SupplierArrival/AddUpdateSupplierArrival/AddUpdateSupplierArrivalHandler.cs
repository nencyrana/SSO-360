using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddUpdateSupplierArrival
{
    public class AddUpdateSupplierArrivalHandler(
    ISupplierArrivalService supplierArrivalService,
    IHelperService helperService,
    ILogger<AddUpdateSupplierArrivalHandler> logger)
    : IRequestHandler<AddUpdateSupplierArrivalCommand, Result>
    {
        public async Task<Result> Handle(AddUpdateSupplierArrivalCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(() =>
                supplierArrivalService.AddUpdateSupplierArrivalAsync(request, cancellationToken),
                logger
            );
        }
    }

}
