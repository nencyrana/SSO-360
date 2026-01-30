using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ProductSearch)]
    public class ProductSearch
    {
        [Key]
        public int ProductSearchId { get; set; }
        public int WarehouseId { get; set; }
        public int CustomerId { get; set; }
        public int GroupNumber { get; set; }
        [StringLength(20)]
        public string OrderNumber { get; set; } = string.Empty;
        [StringLength(70)]
        public string ProductCode { get; set; } = string.Empty;
        [StringLength(60)]
        public string BarCode { get; set; } = string.Empty;
        [StringLength(30)]
        public string ExternalCode { get; set; } = string.Empty;
        [StringLength(60)]
        public string BarCodeInternal { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int State { get; set; }
        [StringLength(100)]
        public string PrimaryInformation { get; set; } = string.Empty;
        [StringLength(100)]
        public string SecondaryInformation { get; set; } = string.Empty;
        [StringLength(40)]
        public string CreatedLogin { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        [StringLength(40)]
        public string? ResolutionLogin { get; set; }
        public DateTime? ResolutionDate { get; set; }
    }
}
