using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.DownloadInvoiceReturn
{
    public class DownloadInvoiceReturnQuery : IRequest<Result>
    {
        public string ReturnNumber { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
    }

}
