using Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxNumberChange;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleValidateClick
{
    public class HandleValidateClickCommand : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string BoxNumber { get; set; }
        public string BoxWeight { get; set; }
        public string OrderNature { get; set; }
        public string ProductOut { get; set; }
        public List<OrderProductsResult> OrderProductsResult { get; set; }
        public bool FirstControl { get; set; }
    }
}
