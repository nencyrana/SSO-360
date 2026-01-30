using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrders
{
    public class GetSupplierOrdersResult : IRequest<Result>
    {
        public string? DeliveryOrderState { get; set; } = "";
        public string? OrderNumber { get; set; }
        public string? SupplierName { get; set; }
        public string? State { get; set; }
        public string? StateLabel { get; set; }
        public DateTime? ArrivalDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? OrderedDate { get; set; }
        public int SupplierOrderId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? CustomsDeclarationId { get; set; }
        public string? CustomsDeclarationNumber { get; set; }
        public string? Comment { get; set; }
        public string? DeliveryOrderNumber { get; set; }
        public string? ExternalOrderNumber { get; set; }
        public int InitialQuantity { get; set; }
        public int CurrentQuantity { get; set; }
        public int ToleratedRetailCount { get; set; }
        public int TotalOrderedQuantity { get; set; }
        public int TotalQuantity { get; set; }
        public string? ReceptionTolerance { get; set; }
        public bool ImaNumberEnable { get; set; }
        public string? DeliveryOrderText { get; set; }
    }
}
