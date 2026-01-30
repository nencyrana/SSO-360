using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetCustomerOrder
{
    public class GetCustomerOrderHandler(IReturnService returnService,
        IUserContext userContext,
        ILogger<GetCustomerOrderHandler> logger,
        IHelperService helperService) : IRequestHandler<GetCustomerOrderQuery, Result>
    {
        public async Task<Result> Handle(GetCustomerOrderQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                IEnumerable<Results.RetourRechercheResult> customerOrders = await returnService.GetCustomerOrderAsync(query, customerId, cancellationToken);
                return Result.Success(customerOrders);
            }, logger);
           
        }
    }
}
