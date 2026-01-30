using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GenerateCustomerReturn
{
    public class GenerateCustomerReturnHandler(IReturnService returnService, ILogger<GenerateCustomerReturnHandler> logger, IHelperService helperService) : IRequestHandler<GenerateCustomerReturnCommand, Result>
    {
        public async Task<Result> Handle(GenerateCustomerReturnCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await returnService.GenerateCustomerReturnAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
