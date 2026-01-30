using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Prelevment.ProductCodeChange
{
    public class ProductCodeChangeHandler(IHelperService helperService,
        IPrelevementService prelevementService,
        ILogger<ProductCodeChangeHandler> logger) : IRequestHandler<ProductCodeChangeCommand, Result>
    {
        public async Task<Result> Handle(ProductCodeChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                ProductCodeChangeResult data = await prelevementService.ProductTextChangedAsync(command, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
