using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ProductInOrderPackagingInstruction)]
    public class ProductInOrderPackagingInstruction
    {
        [Key]
        public int ProductInOrderPackagingInstructionId { get; set; }

        [Required]
        public int PackagingInstructionId { get; set; }

        [Required]
        public int ProductId { get; set; }
    }
}
