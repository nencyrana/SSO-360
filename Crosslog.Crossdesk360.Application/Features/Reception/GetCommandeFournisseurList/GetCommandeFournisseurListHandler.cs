using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Reception.GenerateOrderingGroup;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetCommandeFournisseurList
{
    public class GetCommandeFournisseurListHandler(IReceptionService receptionService, ILogger<GetCommandeFournisseurListHandler> logger, IHelperService helperService) : IRequestHandler<GetCommandeFournisseurListCommand, Result>
    {
        public async Task<Result> Handle(GetCommandeFournisseurListCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                GetCommandeFournisseurListResult result = await receptionService.GetCommandeFournisseurListAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
