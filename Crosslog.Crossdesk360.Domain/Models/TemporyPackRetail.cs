using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.TemporaryPackRetail)]
    public class TemporaryPackRetail
    {
        [Key]
        public int TemporaryPackRetailId { get; set; }
        public int TemporaryPackId { get; set; }
        [MaxLength(70)]
        public string? ProductCode { get; set; }
        public int Quantity { get; set; }
        public int QuantityChecked { get; set; } = 0;

        [ForeignKey(nameof(TemporaryPackId))]
        public TemporaryPack TemporaryPack { get; set; }
    }
}
