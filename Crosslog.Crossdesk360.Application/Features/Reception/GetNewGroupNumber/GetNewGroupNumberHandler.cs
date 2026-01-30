using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetNewGroupNumber
{
    public class GetNewGroupNumberHandler(IReceptionService receptionService, ILogger<GetNewGroupNumberHandler> logger, IHelperService helperService) : IRequestHandler<GetNewGroupNumberCommand, Result>
    {
        public async Task<Result> Handle(GetNewGroupNumberCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await receptionService.GetNewGroupNumberAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
