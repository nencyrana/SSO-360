using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderingGroupPack)]
    public class OrderingGroupPack
    {
        [Key]
        public int OrderingGroupPackId { get; set; }

        [Required]
        public int GroupNumber { get; set; }

        [Required]
        public int State { get; set; } = 0;

        [MaxLength(25)]
        public string? FinishedLogin { get; set; }
    }
}
