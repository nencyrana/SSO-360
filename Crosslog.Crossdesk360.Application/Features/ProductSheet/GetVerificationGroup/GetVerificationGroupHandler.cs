using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.GetStockVerificationList;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.GetVerificationGroup
{
    public class GetVerificationGroupHandler(IProductSheetService productSheetService, IHelperService _helperService,
                               ILogger<GetStockVerificationListHandler> logger) : IRequestHandler<GetVerificationGroupQuery, Result>
    {
        public async Task<Result> Handle(GetVerificationGroupQuery request, CancellationToken cancellationToken)
        {
            return await _helperService.ReturnResultAsync(async () =>
            {
                var result = await productSheetService.GetVerificationGroupAsync(
                    request.SelectedWarhehouseId,
                    request.SelectedCustomerId,
                    cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
