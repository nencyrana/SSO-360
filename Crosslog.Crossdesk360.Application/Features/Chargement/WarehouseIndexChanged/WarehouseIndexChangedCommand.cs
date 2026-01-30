using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Chargement.WarehouseIndexChanged
{
    public class WarehouseIndexChangedQuery : IRequest<Result>
    {
        public int WarehouseId { get; set; }
    }
}
