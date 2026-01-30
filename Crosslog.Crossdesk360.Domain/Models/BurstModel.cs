using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.BurstModel)]
    public class BurstModel
    {
        [Key]
        public int BurstModelId { get; set; }
        public int BurstId { get; set; }
        public int State { get; set; }
        [StringLength(25)]
        public string Model { get; set; }
        [StringLength(25)]
        public string? Login { get; set; }
    }
}
