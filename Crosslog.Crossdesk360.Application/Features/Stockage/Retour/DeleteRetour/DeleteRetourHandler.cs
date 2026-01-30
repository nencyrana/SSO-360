using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.DeleteRetour
{
    public class DeleteRetourHandler(IReturnService retourService,IHelperService helperService,ILogger<DeleteRetourHandler> logger)
     : IRequestHandler<DeleteRetourCommand, Result>
    {
        public async Task<Result> Handle(DeleteRetourCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await retourService.DeleteRetourAsync(request.OrderReturnId, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }


}
