using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductStockRatio
{
    public class UpdateProductStockRatioCommand: IRequest<Result>
    {
        public string ProductCode { get; set; }
        public decimal ProductStockRatio { get; set; }
    }
}
