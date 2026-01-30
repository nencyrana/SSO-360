using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.MonoProductService;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.MonoProduct.Conditionnement.ConditionnementProductCodeChange
{
    public class ConditionnementProductCodeChangeHandler(IHelperService helperService,
        IConditionnementService conditionnementService,
        ILogger<ConditionnementProductCodeChangeHandler> logger) : IRequestHandler<ConditionnementProductCodeChangeCommand, Result>
    {
        public async Task<Result> Handle(ConditionnementProductCodeChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                ConditionnementProductCodeChangeResult result = await conditionnementService.ProductTextChangeAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
