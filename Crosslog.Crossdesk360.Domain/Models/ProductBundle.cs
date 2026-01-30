using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ProductBundle)]
    public class ProductBundle
    {
        [Key]
        public int ProductBundleId { get; set; }
        public int CustomerId { get; set; }
        public string Code { get; set; }
        public string? ProductCode { get; set; }
        public int Quantity { get; set; }
    }
}
