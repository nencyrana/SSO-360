using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalContact;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetContactsForCustomer
{
    public class GetContactsForCustomerHandler(ISupplierArrivalService supplierArrivalService, ILogger<GetContactsForCustomerHandler> logger, IHelperService helperService, IUserContext userContext) : IRequestHandler<GetContactsForCustomerQuery, Result>
    {
        public async Task<Result> Handle(GetContactsForCustomerQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<SupplierArrivalContactResult> result = await supplierArrivalService.GetContactsForCustomerAsync(userContext.CustomerId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
