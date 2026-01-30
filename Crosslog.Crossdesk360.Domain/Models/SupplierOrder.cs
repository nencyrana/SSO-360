using Crosslog.Crossdesk360.Domain.Models.GlobalTools;
using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.SupplierOrder)]
    public class SupplierOrder
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupplierOrderId { get; set; }

        public int CustomerId { get; set; }

        public string OrderNumber { get; set; } = default!;

        public string? SupplierName { get; set; }

        public string State { get; set; } = default!;

        public DateTime CreatedDate { get; set; }

        public DateTime UpdatedDate { get; set; }

        public DateTime? ArrivalDate { get; set; }

        public DateTime? OrderedDate { get; set; }

        public int? OrderingGroupNumber { get; set; }

        public int? CustomsDeclarationId { get; set; }

        public int DeliveryOrderState { get; set; }

        public string? DeliveryOrderNumber { get; set; }

        public string? OrderNumberMother { get; set; }

        public string? Comment { get; set; }

        public string? ExternalOrderNumber { get; set; }

        public DateTime? DeliveryDate { get; set; }
        public ICollection<SupplierOrderRetail>? SupplierOrderRetails { get; }
        public ICollection<StockEvent>? StockEvent { get; set; }

    }

}