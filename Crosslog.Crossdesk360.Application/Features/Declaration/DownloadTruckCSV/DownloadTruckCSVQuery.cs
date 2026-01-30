using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Declaration.DownloadTruckCSV
{
    public class DownloadTruckCSVQuery : IRequest<Result>
    {
        public string TruckTxt { get; set; } = string.Empty;
    }
}
