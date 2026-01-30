using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetMappingFields
{
    public class GetMappingFieldsHandler(IImportOrderService importOrderService, ILogger<GetMappingFieldsHandler> logger, IHelperService helperService)
        : IRequestHandler<GetMappingFieldsQuery, Result>
    {
        public async Task<Result> Handle(GetMappingFieldsQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<StandardListResult> result = await importOrderService.GetMappingFieldsAsync(request.Type, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
