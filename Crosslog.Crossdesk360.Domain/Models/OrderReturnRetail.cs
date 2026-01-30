using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderReturnRetail)]
    public class OrderReturnRetail
    {
        [Key]
        public int OrderReturnRetailId { get; set; }
        public int? CustomerId { get; set; }
        [ForeignKey(nameof(OrderReturn))]
        public int OrderReturnId { get; set; }
        public string? ProductCode { get; set; } 
        public int ProductQuantity { get; set; }
        public int ProductQuantityReceipt { get; set; } 
        public string? OrderReturnMotiveCode { get; set; } 
        public string? OrderReturnProductQualityCode { get; set; } 
        public string? Comment { get; set; }
        public virtual OrderReturn? OrderReturn { get; set; }

        public virtual ICollection<OrderReturnRetailInformation> OrderReturnRetailInformation { get; set; }
    }
}
