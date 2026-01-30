using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrders
{
    public class GetSupplierOrdersQuery : IRequest<Result>
    {
        public string DeliveryOrderState { get; set; } = string.Empty;
        public string? OrderNumber { get; set; }
        public string? SupplierName { get; set; }
        public string? State { get; set; }
        public string? StateLabel { get; set; }
        public string? ProductCode { get; set; }
        public DateTime? ArrivalDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? OrderedDate { get; set; }
        public int InitialQuantity { get; set; }
        public int CurrentQuantity { get; set; }
        public int ToleratedRetailCount { get; set; }
        public int TotalOrderedQuantity { get; set; }
        public int TotalQuantity { get; set; }
        public string ReceptionTolerance { get; set; } = string.Empty;
        public DateTime? DateCreaDebut { get; set; }
        public DateTime? DateCreaFin { get; set; }
        public DateTime? DateEtatDebut { get; set; }
        public DateTime? DateEtatFin { get; set; }
        public int Origine { get; set; }
        public bool QuickSearch { get; set; } = false;
        public string? SearchTerm { get; set; }
        public string? SupplierArrivalRetailId { get; set; }

    }
}
