using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetProductAssortmentSector
{
    public class GetProductAssortmentSectorQuery: IRequest<Result>
    {
        public int ProductAssortmentId { get; set; }
        public int Quantity { get; set; }
        }
}
