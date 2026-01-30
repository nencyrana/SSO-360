using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.PackagingInstruction)]
    public class PackagingInstruction
    {
        [Key]
        public int PackagingInstructionId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int Code { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;
    }
}
