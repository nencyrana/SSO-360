using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.ReprintOrderDocuments
{
    public class ReprintOrderDocumentsHandler(IPreparationService preparationService,
        ILogger<ReprintOrderDocumentsHandler> logger,
        IHelperService helperService) : IRequestHandler<ReprintOrderDocumentsCommand, Result>
    {
        public async Task<Result> Handle(ReprintOrderDocumentsCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                ReprintOrderDocumentsResult result = await preparationService.ReprintOrderDocumentsAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
