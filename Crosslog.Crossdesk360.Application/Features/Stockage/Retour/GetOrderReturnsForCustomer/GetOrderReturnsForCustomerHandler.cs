using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetOrderReturnsForCustomer
{
    public class GetOrderReturnsForCustomerHandler(
    IReturnService returnService,
    IHelperService helperService,
    ILogger<GetOrderReturnsForCustomerHandler> logger)
    : IRequestHandler<GetOrderReturnsForCustomerQuery, Result>
    {
        public async Task<Result> Handle(GetOrderReturnsForCustomerQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var results = await returnService.GetOrderReturnsForCustomerAsync(request, cancellationToken);
                return Result.Success(results);
            }, logger);
        }
    }
}
