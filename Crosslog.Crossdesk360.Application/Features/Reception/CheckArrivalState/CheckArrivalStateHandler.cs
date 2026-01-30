using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.CheckArrivalState
{
    public class CheckArrivalStateHandler(ISupplierArrivalService supplierArrivalService, ILogger<CheckArrivalStateHandler> logger, IHelperService helperService) : IRequestHandler<CheckArrivalStateQuery, Result>
    {
        public async Task<Result> Handle(CheckArrivalStateQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int result = await supplierArrivalService.GetArrivalStateAsync(query.ArrivalId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
