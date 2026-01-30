using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.PreTri.ProductCodeChange
{
    public class ProductCodeChangeHandler(IHelperService helperService,
        IPreTriService preTriService,
        ILogger<ProductCodeChangeHandler> logger) : IRequestHandler<PreTriProductCodeChangeCommand, Result>
    {
        public async Task<Result> Handle(PreTriProductCodeChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await preTriService.ProductCodeChangeAsync(command, cancellationToken);
            }, logger);
        }
    }
}
