using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Product.GetByCode;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetBundleContent
{
    public class GetProductTabsInformationHandler(IProductService productService,
     IMessageService messageService,
     ILogger<GetProductTabsInformationHandler> logger,
     IHelperService helperService) : IRequestHandler<GetProductTabsInformationQuery, Result>
    {
        public async Task<Result> Handle(GetProductTabsInformationQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                 GetProductTabsInformationResult result = await productService.GetProductTabsInformationAsync(query, cancellationToken);
                 return Result.Success(result);
            }, logger);
        }
    }
}
