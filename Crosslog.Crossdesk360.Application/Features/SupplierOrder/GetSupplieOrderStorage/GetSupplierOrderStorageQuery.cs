using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplieOrderStorage
{
    public class GetSupplierOrderStorageQuery : IRequest<Result>
    {
        public string OrderNumber { get; set; }
    }
}
