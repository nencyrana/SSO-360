using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetOrderReturnMotive;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetOrderReturn
{
    public class GetOrderReturnHandler(IReturnService returnService, ILogger<GetOrderReturnMotiveHandler> logger, IHelperService helperService, IUserContext userContext) : IRequestHandler<GetOrderReturnQuery, Result>
    {
        public async Task<Result> Handle(GetOrderReturnQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                return await returnService.GetOrderReturnAsync(query.ReturnNumber, customerId, cancellationToken);
            }, logger);
        }
    }
}
