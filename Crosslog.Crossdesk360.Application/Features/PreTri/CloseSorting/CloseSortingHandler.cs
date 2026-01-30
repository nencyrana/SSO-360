using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.PreTri.CloseSorting
{
    public class CloseSortingHandler(IHelperService helperService,
        IPreTriService preTriService,
        ILogger<CloseSortingHandler> logger) : IRequestHandler<CloseSortingQuery, Result>
    {
        public async Task<Result> Handle(CloseSortingQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await preTriService.ClotureSortingAsync(cancellationToken);
            }, logger);
        }
    }
}
