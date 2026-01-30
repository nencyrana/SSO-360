using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.PrintSingleDocument
{
    public class PrintSingleDocumentCommand : IRequest<Result>
    {
        public string CurrentDocumentType { get; set; }
        public string DocumentGuid { get; set; }
        public string PrinterDocumentSpeciauxName { get; set; }
        public string PrinterParcelName { get; set; }
        public string PrinterDocumentName { get; set; }
    }
}
