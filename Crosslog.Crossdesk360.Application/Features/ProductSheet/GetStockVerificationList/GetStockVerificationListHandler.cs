using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.GetStockVerificationList
{
    public class GetStockVerificationListHandler(IProductSheetService productSheetService,IHelperService _helperService,
                               ILogger<GetStockVerificationListHandler> logger) : IRequestHandler<GetStockVerificationListQuery, Result>
    {

        public async Task<Result> Handle(GetStockVerificationListQuery request, CancellationToken cancellationToken)
        {
            return await _helperService.ReturnResultAsync(async () =>
            {
                var result = await productSheetService.GetStockVerificationListAsync(request.GroupNumber, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }

}
