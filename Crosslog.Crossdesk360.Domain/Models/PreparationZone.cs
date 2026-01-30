using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.PreparationZone)]
    public class PreparationZone
    {
        [Key]
        public int PreparationZoneId { get; set; }
        public int WarehouseId { get; set; }

        [MaxLength(20)]
        public string Code { get; set; }

        public int? BurstGlobalGroupId { get; set; }
        public DateTime? UpdatedDate { get; set; }

        [MaxLength(25)]
        public string? Login { get; set; }

        public int State { get; set; }

    }
}
