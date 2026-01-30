using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductAssortment
{
    public class UpdateProductAssortmentCommand: IRequest<Result>
    {
        public string ProductCode { get; set; }
        public int ProductAssortmentId { get; set; }
        public int Quantity { get; set; }
    }
}
