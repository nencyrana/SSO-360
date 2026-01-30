using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Burst)]
    public class Burst
    {
        public int BurstId { get; set; }
        public int CustomerId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? FinishedDate { get; set; }
        public string State { get; set; } = string.Empty;
        public string? BoxNumber { get; set; }
        public DateTime? PickingStart { get; set; }
        public DateTime? PickingEnd { get; set; }
        public string? PickingLogin { get; set; }
        public DateTime? SortingStart { get; set; }
        public DateTime? SortingEnd { get; set; }
        public string? SortingLogin { get; set; }
        public int? Type { get; set; }
        public string OrderNature { get; set; } = "0";
    }
}
