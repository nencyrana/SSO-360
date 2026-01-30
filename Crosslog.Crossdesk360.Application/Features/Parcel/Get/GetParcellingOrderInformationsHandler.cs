using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Parcel.Get
{
    public class GetParcelingOrderInformationHandler(IParcelingService parcelingService, ILogger<GetParcelingOrderInformationHandler> logger, IHelperService helperService) : IRequestHandler<GetParcelingOrderInformationQuery, Result>
    {
        public async Task<Result> Handle(GetParcelingOrderInformationQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result parcelingData = await parcelingService.GetParcelingOrderInformationAsync(query.Identifier, query.WarehouseId, cancellationToken);
                return parcelingData;
            }, logger);
        }
    }
}
