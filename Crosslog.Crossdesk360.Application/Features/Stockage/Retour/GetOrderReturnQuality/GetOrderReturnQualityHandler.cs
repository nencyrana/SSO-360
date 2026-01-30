using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetOrderReturnQuality
{
    public class GetOrderReturnQualityHandler(IReturnService returnService, ILogger<GetOrderReturnQualityHandler> logger, IHelperService helperService, IUserContext userContext) : IRequestHandler<GetOrderReturnQualityQuery, Result>
    {
        public async Task<Result> Handle(GetOrderReturnQualityQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                IEnumerable<Results.OrderReturnProductQualityResult> response = await returnService.GetOrderReturnQualityAsync(customerId, cancellationToken);
                return Result.Success(response);
            }, logger);
        }
    }
}
