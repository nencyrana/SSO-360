using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models.CrossFlow
{
    [Table(AppConsts.Tables.Product)]
    public class ProductCrossFlow
    {
        [Key]
        public Guid ProductId { get; set; }
        public Guid CustomerId { get; set; }
        public long Code { get; set; }
        public int? Quantity { get; set; }
        public required string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public short SynchronizedCrosslog { get; set; }
        public short SynchronizedPrestashop { get; set; }
        public short Nature { get; set; }
        [MaxLength(70)]
        public string? SecondaryCode { get; set; }
        public char Type { get; set; }
        public Guid? BrandId { get; set; }
        public short Active { get; set; }
        public Guid? ShopId { get; set; }
    }
}
