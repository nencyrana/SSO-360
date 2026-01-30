using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ProductComponent)]
    public class ProductComponent
    {
        [Key]
        public int ProductComponentId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [MaxLength(70)]
        public string? ProductCode { get; set; }

        [Required]
        public string ComponentCode { get; set; } = string.Empty;

        [Required]
        public int Quantity { get; set; }
    }
}
