using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderState)]
    public class OrderState
    {
        [Key]
        public int OrderStateId { get; set; }

        [Required]
        [StringLength(3)]
        public string Code { get; set; } = null!;

        [StringLength(3)]
        public string? PartialCode { get; set; }

        [Required]
        [StringLength(3)]
        public string GlobalCode { get; set; } = "0";

        [Required]
        [StringLength(70)]
        public string Label { get; set; } = "0";

        [Required]
        public int Rank { get; set; } = 0;

        [Required]
        public int Display { get; set; } = 0;
    }
}
