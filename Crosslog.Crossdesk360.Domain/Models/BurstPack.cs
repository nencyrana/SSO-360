using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.BurstPack)]
    public class BurstPack
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BurstPackId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int BurstPackTypeId { get; set; }

        [Required]
        public int BurstPackStateId { get; set; }

        [Required]
        public int AuthenticationUserId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [MaxLength(500)]
        public string? Comment { get; set; }
    }
}
