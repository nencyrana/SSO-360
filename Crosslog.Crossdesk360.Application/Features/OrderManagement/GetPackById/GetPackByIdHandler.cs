using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetPackById
{
    public class GetPackByIdHandler(IPackService packService, IHelperService helperService, ILogger<GetPackByIdHandler> logger)
            : IRequestHandler<GetPackByIdQuery, Result>
    {
        public async Task<Result> Handle(GetPackByIdQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await packService.GetPackByIdAsync(query.PackId, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
