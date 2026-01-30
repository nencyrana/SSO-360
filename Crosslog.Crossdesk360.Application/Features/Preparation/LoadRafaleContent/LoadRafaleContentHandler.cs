using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.LoadRafaleContent
{
    public class LoadRafaleContentHandler(IPreparationService preparationService,
        ILogger<LoadRafaleContentHandler> logger,
        IHelperService helperService) : IRequestHandler<LoadRafaleContentQuery, Result>
    {
        public async Task<Result> Handle(LoadRafaleContentQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                LoadRafaleContentResult result = await preparationService.LoadRafaleContentAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
