using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetOrderDocumentPdf
{
    public class GetOrderDocumentPdfQuery : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string DocType { get; set; }
        public string DocId { get; set; }
    }
}
