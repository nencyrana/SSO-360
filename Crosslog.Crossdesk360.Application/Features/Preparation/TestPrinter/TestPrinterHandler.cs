using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.TestPrinter
{
    public class TestPrinterHandler(IPreparationService preparationService,
        ILogger<TestPrinterHandler> logger,
        IHelperService helperService) : IRequestHandler<TestPrinterCommand, Result>
    {
        public async Task<Result> Handle(TestPrinterCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await preparationService.TestPrinterAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
