using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.BurstRetail)]
    public class BurstRetail
    {
        public int BurstRetailId { get; set; }
        public int BurstId { get; set; }
        public int? BurstModelId { get; set; }
        public int CustomerId { get; set; }
        public string? ProductCode { get; set; }
        public string? BarCode { get; set; }
        public int? LocationId { get; set; }
        public int Quantity { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int SortedQuantity { get; set; }
        public int PickedQuantity { get; set; }
        public int SortedInitialQuantity { get; set; }
        public DateTime? PickingTime { get; set; }
        public DateTime? SortingTime { get; set; }
        public string? PickingLogin { get; set; }
        public string? SortingLogin { get; set; }
        public string? BarCodeInternal { get; set; }
        public string? ExternalCode { get; set; }
        public int PickingMultiLot { get; set; }
        public short PickingBlocked { get; set; }
        public DateTime BurstRetailCreatedDate { get; set; }
    }
}
