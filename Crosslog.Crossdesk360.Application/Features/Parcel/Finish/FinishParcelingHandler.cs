using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text;

namespace Crosslog.Crossdesk360.Application.Features.Parcel.Finish
{
    public class FinishParcelingHandler(IParcelingService parcelingService,
        ILogger<FinishParcelingHandler> logger,
        IMessageService messageService,
        IAuthService authService,
        IPrinterService printerService,
        IGlobalCustomerService globalCustomerService,
        IHelperService helperService
        ) : IRequestHandler<FinishParcelingCommand, Result>
    {
        public async Task<Result> Handle(FinishParcelingCommand command,
            CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                StringBuilder sb = new();
                Stopwatch timer = new();

                timer.Start();
                sb.Append($"Calling GetWarehouseAuthTokenAsync API...");
                string token = await authService.GetWarehouseAuthTokenAsync(cancellationToken);

                timer.Stop();
                long elapsedMilliseconds = timer.ElapsedMilliseconds;

                sb.Append($"Time taken by the GetWarehouseAuthTokenAsync API {elapsedMilliseconds}");

                if (string.IsNullOrEmpty(token)) return Result.Failure(await messageService.GetErrorMessage(ClientErrors.InvalidToken,
                    cancellationToken));

                Domain.Results.PrinterAddressResult? printer = await printerService.GetPrinterByNameAsync(command.PrinterParcelName, cancellationToken);
                command.PrinterUrl = printer.Url;
                command.PrinterParcelFormat = printer.Format;
                command.CrossDesk360User = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);

                timer.Reset();  // Reset the timer to 0
                timer.Start();
                sb.Append($" | Calling FinishParcelingAsync API...");
                Result result = await parcelingService.FinishParcelingAsync(command, token, cancellationToken);
                timer.Stop();
                elapsedMilliseconds = timer.ElapsedMilliseconds;
                sb.Append($" | Time taken by the FinishParcelingAsync API {elapsedMilliseconds}");
                result.MetaMessage = sb.ToString();
                return result;
            }, logger);
        }
    }
}
