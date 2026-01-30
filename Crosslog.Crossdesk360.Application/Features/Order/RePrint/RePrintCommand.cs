using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.RePrint
{
    public class RePrintCommand:IRequest<Result>
    {
        public string PackNumber {  get; set; }
        public string PrinterParcelName { get; set; }
        public string PrinterParcelFormat { get; set; }
    }
}
