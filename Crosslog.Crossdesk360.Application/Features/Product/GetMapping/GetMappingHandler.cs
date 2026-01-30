using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Product.GetMapping.Crosslog.Crossdesk360.Application.Features.Mapping.Get;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetMapping
{
    public class GetMappingHandler(IImportOrderService importOrderService, ILogger<GetMappingHandler> logger, IHelperService helperService)
       : IRequestHandler<GetMappingQuery, Result>
    {
        public async Task<Result> Handle(GetMappingQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                MappingImportResult result = await importOrderService.GetMappingAsync(request.MappingImportId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
