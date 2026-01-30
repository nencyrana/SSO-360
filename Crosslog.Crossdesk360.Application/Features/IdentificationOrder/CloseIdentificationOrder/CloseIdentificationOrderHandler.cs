using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.IdentificationOrder.CloseIdentificationOrder
{
    public class CloseIdentificationOrderHandler(IHelperService helperService,
        IIdentificationOrderService identificationOrderService,
        ILogger<CloseIdentificationOrderHandler> logger) : IRequestHandler<CloseIdentificationOrderQuery, Result>
    {
        public async Task<Result> Handle(CloseIdentificationOrderQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await identificationOrderService.CloseCommandeFournisseurAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
