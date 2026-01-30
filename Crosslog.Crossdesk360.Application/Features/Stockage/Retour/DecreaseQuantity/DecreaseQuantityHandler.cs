using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.DecreaseQuantity
{
    public class DecreaseQuantityHandler(IReturnService returnService, ILogger<DecreaseQuantityHandler> logger, IHelperService helperService) : IRequestHandler<DecreaseQuantityCommand, Result>
    {
        public async Task<Result> Handle(DecreaseQuantityCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool response = await returnService.DecreaseQuantityAsync(request, cancellationToken);
                return Result.Success(response);
            }, logger);
        }
    }
}
