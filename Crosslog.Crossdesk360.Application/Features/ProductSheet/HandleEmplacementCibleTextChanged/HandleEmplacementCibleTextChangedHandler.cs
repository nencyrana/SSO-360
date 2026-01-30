using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementCibleTextChanged
{
    public class HandleEmplacementCibleTextChangedHandler(
    IProductSheetService productSheetService,
    IHelperService helperService,
    ILogger<HandleEmplacementCibleTextChangedHandler> logger)
    : IRequestHandler<HandleEmplacementCibleTextChangedCommand, Result>
    {
        public async Task<Result> Handle(
            HandleEmplacementCibleTextChangedCommand request,
            CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                HandleEmplacementCibleTextChangedResponse response = await productSheetService.HandleEmplacementCibleTextChanged(
                    request,
                    cancellationToken);

                return Result.Success(response);
            }, logger);
        }
    }

}
