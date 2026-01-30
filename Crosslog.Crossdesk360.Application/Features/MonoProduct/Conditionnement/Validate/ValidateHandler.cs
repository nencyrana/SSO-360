using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.MonoProductService;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.MonoProduct.Conditionnement.Validate
{
    public class ValidateHandler(IHelperService helperService,
        IConditionnementService conditionnementService,
        ILogger<ValidateHandler> logger) : IRequestHandler<ValidateCommand, Result>
    {
        public async Task<Result> Handle(ValidateCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await conditionnementService.ValidateConditionnementAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
