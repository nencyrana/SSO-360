using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetImportModel
{
    public class GetImportModelHandler(IImportOrderService importOrderService, ILogger<GetImportModelHandler> logger, IHelperService helperService) : IRequestHandler<GetImportModelQuery, Result>
    {
        public async Task<Result> Handle(GetImportModelQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<StandardListResult> result = await importOrderService.GetImportModelAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
