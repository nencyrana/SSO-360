using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.CreateSupplierArrivalReception
{
    public class CreateSupplierArrivalReceptionHandler(
    ISupplierArrivalService supplierArrivalService,
    IHelperService helperService,
    ILogger<CreateSupplierArrivalReceptionHandler> logger)
    : IRequestHandler<CreateSupplierArrivalReceptionCommand, Result>
    {
        public async Task<Result> Handle(CreateSupplierArrivalReceptionCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await supplierArrivalService.CreateSupplierArrivalReceptionAsync(request, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }

}
