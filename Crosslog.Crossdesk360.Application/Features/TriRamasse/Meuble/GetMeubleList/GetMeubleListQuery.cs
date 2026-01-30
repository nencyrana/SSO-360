using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.TriRamasse.Meuble.GetMeubleList
{
    public class GetMeubleListQuery : IRequest<Result>
    {
        public int? WarehouseId { get; set; }
        public int? CustomerGroupId { get; set; }
    }
}
