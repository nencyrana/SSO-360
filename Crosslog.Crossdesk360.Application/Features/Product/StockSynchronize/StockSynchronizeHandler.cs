using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Crosslog.Crossdesk360.Application.Features.Product.StockSynchronize
{

    public class StockSynchronizeHandler(IProductService productService,
        ILogger<StockSynchronizeHandler> logger,
        IUserContext userContext,
        IMessageService messageService,
        IHelperService helperService) : IRequestHandler<StockSynchronizeCommand, Result>
    {
        public async Task<Result> Handle(StockSynchronizeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Guid customerGuid = userContext.CustomerGuid;
                int customerId = userContext.CustomerId;

                int synchonizedproducts = await productService.StockSynchronizeAsync(customerGuid,
                    customerId,
                    command.SaleName,
                    cancellationToken);

                string message = (await messageService.GetLocalizedMessageAsync(SuccessResult.StockSynchronized, cancellationToken))
                              .Replace("{count}", synchonizedproducts.ToString(CultureInfo.InvariantCulture), StringComparison.InvariantCulture)
                              .Replace("{time}", $"{Math.Round((0.5 * synchonizedproducts) / 60, MidpointRounding.AwayFromZero)}", StringComparison.InvariantCulture);

                return Result.Success(synchonizedproducts, message: message);
            }, logger);
        }
    }
}
