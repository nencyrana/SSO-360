using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.SortingLocationRetail)]
    public class SortingLocationRetail
    {
        [Key]
        public int SortingLocationRetailId { get; set; }
        public int SortingLocationId { get; set; }
        [Required]
        [MaxLength(70)]
        public string? ProductCode { get; set; }
        [Required]
        [MaxLength(60)]
        public string? BarCode { get; set; }
        public int TotalQuantity { get; set; }
        public int RemainingQuantity { get; set; }
        [MaxLength(30)]
        public string? ExternalCode { get; set; }
        public int CurrentQuantity { get; set; }
        [MaxLength(60)]
        public string? BarCodeInternal { get; set; }
    }

}
