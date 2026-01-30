using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.BurstGlobal)]
    public class BurstGlobal
    {
        [Key]
        public int BurstGlobalId { get; set; }

        public int BurstGlobalGroupId { get; set; }
        public int WarehouseId { get; set; }
        public int CustomerId { get; set; }

        [MaxLength(20)]
        public string OrderNumber { get; set; }

        [MaxLength(30)]
        public string? ProductCode { get; set; }

        [MaxLength(60)]
        public string? BarCode { get; set; }

        [MaxLength(30)]
        public string? ExternalCode { get; set; }

        [MaxLength(60)]
        public string? BarCodeInternal { get; set; }

        public int? LocationId { get; set; }
        public int ProcessType { get; set; }
        public int Doubloon { get; set; }
        public int DeferredPreparation { get; set; }

        public DateTime CreatedDate { get; set; }

        public int State { get; set; }

        public DateTime? PickingTime { get; set; }

        [MaxLength(50)]
        public string? PickingLogin { get; set; }

        public int? PreparationZoneId { get; set; }
        public int? TemporaryPackId { get; set; }

        [MaxLength(50)]
        public string? ParcelBarCode { get; set; }

        public short PickingBlocked { get; set; }

        public short Priority { get; set; }

        [ForeignKey("PreparationZoneId")]
        public virtual PreparationZone PreparationZone { get; set; }
    }
}
