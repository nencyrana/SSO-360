using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.SupplierOrderRetail)]
    public class SupplierOrderRetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupplierOrderRetailId { get; set; }
        public int CustomerId { get; set; }
        public string OrderNumber { get; set; }
        public string? ProductCode { get; set; }
        public int InitialQuantity { get; set; }
        public int CurrentQuantity { get; set; }
        public int DockingQuantity { get; set; } = 0;
        public DateTime UpdatedDate { get; set; }
        public int? SequentialNumber { get; set; }
        public string? ProductLotCode { get; set; }
        public DateTime? ExpiredDate { get; set; }
    }
}
