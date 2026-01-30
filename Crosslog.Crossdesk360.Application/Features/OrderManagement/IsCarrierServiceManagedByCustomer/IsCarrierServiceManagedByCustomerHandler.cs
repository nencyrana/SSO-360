using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.IsCarrierManagedByCustomer
{
    public class IsCarrierServiceManagedByCustomerHandler(
     IOrderManagementService orderManagementService,
     IHelperService helperService,
     ILogger<IsCarrierServiceManagedByCustomerHandler> logger)
     : IRequestHandler<IsCarrierServiceManagedByCustomerQuery, Result>
    {
        public async Task<Result> Handle(IsCarrierServiceManagedByCustomerQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await orderManagementService.IsCarrierServiceManagedByCustomerAsync(request.OrderId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }

}
