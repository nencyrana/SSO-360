using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Crosslog.Crossdesk360.Application.Features.Declaration.DownloadTruckCSV
{
    public class DownloadTruckCSVHandler(
      IEasyColisService easyColisService,
      IHelperService helperService,
      ILogger<DownloadTruckCSVHandler> logger)
      : IRequestHandler<DownloadTruckCSVQuery, Result>
    {
        public async Task<Result> Handle(DownloadTruckCSVQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                byte[]? bytes =  await easyColisService.ExportTrackingAsync(int.Parse(request.TruckTxt, CultureInfo.InvariantCulture), cancellationToken);
                return Result.Success(bytes);
            }, logger);
        }
    }
}
