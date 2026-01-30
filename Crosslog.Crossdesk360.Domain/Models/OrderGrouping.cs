using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderGrouping)]
    public class OrderGrouping
    {
        [Key]
        [Column("OrderGroupingId")]
        public int OrderGroupingId { get; set; }

        [Column("IsPalletized")]
        public int IsPalletized { get; set; } = 0;

        [Column("IsPalletizationValidated")]
        public short IsPalletizationValidated { get; set; } = 0;

        [Column("AuthorizationNumberPallet")]
        [StringLength(20)]
        public string? AuthorizationNumberPallet { get; set; }

        [Column("UploadPalletDocumentType")]
        public short UploadPalletDocumentType { get; set; } = 0;
        public ICollection<Order> Order { get; set; }
    }
}
