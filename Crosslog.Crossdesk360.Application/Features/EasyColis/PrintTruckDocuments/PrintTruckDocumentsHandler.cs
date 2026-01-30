using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetCommunication;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.PrintTruckDocuments
{
    public class PrintTruckDocumentsHandler(IEasyColisService easyColisService,
        IHelperService helperService,
        ILogger<GetCommunicationHandler> logger)
        : IRequestHandler<PrintTruckDocumentsQuery, Result>
    {
        public async Task<Result> Handle(PrintTruckDocumentsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await easyColisService.PrintTruckDocumentsAsync(query.TruckId, cancellationToken);
            }, logger);
        }
    }
}
