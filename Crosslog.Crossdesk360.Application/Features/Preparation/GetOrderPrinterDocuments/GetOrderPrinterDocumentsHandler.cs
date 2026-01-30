using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.GetOrderPrinterDocuments
{
    public class GetOrderPrinterDocumentsHandler(IPreparationService preparationService,
        ILogger<GetOrderPrinterDocumentsHandler> logger,
        IHelperService helperService) : IRequestHandler<GetOrderPrinterDocumentsQuery, Result>
    {
        public async Task<Result> Handle(GetOrderPrinterDocumentsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                GetOrderPrinterDocumentsResult result = await preparationService.GetOrderPrinterDocumentsAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
