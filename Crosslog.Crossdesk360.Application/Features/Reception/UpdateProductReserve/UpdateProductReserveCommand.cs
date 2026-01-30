using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductReserve
{
    public class UpdateProductReserveCommand: IRequest<Result>
    {
        public string ProductCode { get; set; }
        public string QuantitePicking { get; set; }
        public string SeuilReapro { get; set; }
    }
}
