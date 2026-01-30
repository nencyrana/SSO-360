using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.ValidatePrelevementModele
{
    public class ValidatePrelevementModeleHandler(IHelperService helperService,
        IPrelevementProductService listeModeleService,
        ILogger<ValidatePrelevementModeleHandler> logger) : IRequestHandler<ValidatePrelevementModeleCommand, Result>
    {
        public async Task<Result> Handle(ValidatePrelevementModeleCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool data = await listeModeleService.ValidatePrelevementModeleAsync(command, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
