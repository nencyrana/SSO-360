using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetOrderReturnMotive
{
    public class GetOrderReturnMotiveHandler(IReturnService returnService, ILogger<GetOrderReturnMotiveHandler> logger, IHelperService helperService,IUserContext userContext) : IRequestHandler<GetOrderReturnMotiveQuery, Result>
    {
        public async Task<Result> Handle(GetOrderReturnMotiveQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                IEnumerable<Results.OrderReturnMotiveResult> response = await returnService.GetOrderReturnMotiveAsync(customerId, cancellationToken: cancellationToken);
                return Result.Success(response);
            }, logger);
        }
    }
}
