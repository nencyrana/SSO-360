using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetMaxAndToleratedQuantity
{
    public class GetMaxAndToleratedQuantityHandler(IReceptionService receptionService, ILogger<GetMaxAndToleratedQuantityHandler> logger, IHelperService helperService) : IRequestHandler<GetMaxAndToleratedQuantityQuery, Result>
    {
        public async Task<Result> Handle(GetMaxAndToleratedQuantityQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await receptionService.GetMaxAndToleratedQuantityAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
