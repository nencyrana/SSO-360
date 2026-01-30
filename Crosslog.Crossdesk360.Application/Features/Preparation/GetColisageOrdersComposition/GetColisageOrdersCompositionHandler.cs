using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.GetColisageOrdersComposition
{
    public class GetColisageOrdersCompositionHandler(IPreparationService preparationService,
        ILogger<GetColisageOrdersCompositionHandler> logger,
        IHelperService helperService) : IRequestHandler<GetColisageOrdersCompositionQuery, Result>
    {
        public async Task<Result> Handle(GetColisageOrdersCompositionQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetColisageOrdersCompositionResult> result = await preparationService.GetColisageOrdersCompositionAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
