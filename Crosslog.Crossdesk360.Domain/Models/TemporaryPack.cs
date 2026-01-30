using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.TemporaryPack)]
    public class TemporaryPack
    {
        [Key]
        public int TemporaryPackId { get; set; }

        public int? CustomerId { get; set; }

        [MaxLength(25)]
        public string? OrderNumber { get; set; }

        public int? PackNumber { get; set; }

        [MaxLength(20)]
        public string? PackageType { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Weight { get; set; }

        public DateTime? CreatedDate { get; set; }

        [MaxLength(30)]
        public string? Login { get; set; }

        public int? MasterPackId { get; set; }

        public int? BurstId { get; set; }

        public int Checked { get; set; }
    }

}
