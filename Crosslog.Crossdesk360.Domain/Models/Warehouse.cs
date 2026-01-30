using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Warehouse)]
    public class Warehouse
    {
        [Key]
        public int WarehouseId { get; set; }

        [Required]
        [StringLength(36)]
        public string EstablishmentId { get; set; }

        [Required]
        [StringLength(3)]
        public string Code { get; set; }

        [StringLength(40)]
        public string Name { get; set; }

        [StringLength(45)]
        public string Address1 { get; set; }

        [StringLength(45)]
        public string? Address2 { get; set; }

        [StringLength(10)]
        public string ZipCode { get; set; }

        [StringLength(45)]
        public string City { get; set; }

        [StringLength(45)]
        public string Country { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        public bool? Tracking { get; set; }

        public int? BurstGlobalGroupQuantity { get; set; }

        public int? SupplierArrivalPaletteCount { get; set; }

        [StringLength(200)]
        public string? ContactMail { get; set; }

        [StringLength(200)]
        public string? CustomsCleranceRequestEmail { get; set; }
        public string? Url { get; set; }
        public short ReadOnly { get; set; }
    }
}