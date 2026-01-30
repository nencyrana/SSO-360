using System.ComponentModel.DataAnnotations;

namespace Crosslog.Crossdesk360.Domain.Models.CrossFlow
{
    public class ProductCombination
    {
        [Key]
        public Guid ProductCombinationId { get; set; }
        public Guid ProductId { get; set; }
        [MaxLength(20)]
        public required string Code { get; set; }
        public int? Quantity { get; set; }
        public required string Content { get; set; }
        [MaxLength(70)]
        public string? SecondaryCode { get; set; }
        public short Active { get; set; }
        public short SynchronizedCMS { get; set; }
    }
}
