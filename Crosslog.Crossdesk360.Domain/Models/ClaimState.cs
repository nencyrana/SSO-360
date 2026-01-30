using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ClaimState)]
    public class ClaimState
    {
        [Key]
        public int ClaimStateId { get; set; }
        [Required]
        public int Code { get; set; }
        [Required]
        [MaxLength(255)]
        public string Label { get; set; } = string.Empty;
        [Required]
        [StringLength(3)]
        public string TreatmentCode { get; set; } = string.Empty;
    }

}
