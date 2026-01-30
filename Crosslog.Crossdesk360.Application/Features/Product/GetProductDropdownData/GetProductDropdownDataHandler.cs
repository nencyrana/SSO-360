using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.EasyColis;
using Crosslog.Crossdesk360.Application.Features.Product.GetProductDropdownData;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetDropdownData
{
    public class GetProductDropdownDataHandler(IProductService productService, ILogger<GetProductDropdownDataHandler> logger, IHelperService helperService) : IRequestHandler<GetProductDropdownDataQuery, Result>
    {
        public async Task<Result> Handle(GetProductDropdownDataQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                GetProductDropdownResult result = await productService.GetProductDropdownDataAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
