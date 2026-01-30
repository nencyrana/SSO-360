using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetPackProductDetail
{
    public class GetPackProductDetailHandler(IHelperService helperService,
        IPackService packService,
        ILogger<GetPackProductDetailHandler> logger) : IRequestHandler<GetPackProductDetailQuery, Result>
    {
        public async Task<Result> Handle(GetPackProductDetailQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await packService.GetPackProductDetailAsync(query.PackNumber, cancellationToken);
                return result;
            }, logger);
        }
    }
}
