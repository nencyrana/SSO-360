using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Parcel.Get
{
    public class GetParcelingOrderInformationQuery : IRequest<Result>
    {
        public string Identifier { get; set; }
        public int WarehouseId { get; set; }
    }
}
