using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.StockSupportType)]
    public class StockSupportType
    {
        [Key]
        [Column("StockSupportTypeId")]
        public int StockSupportTypeId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("TypeName")]
        public string TypeName { get; set; }

        [Required]
        [MaxLength(10)]
        [Column("ShortTypeName")]
        public string ShortTypeName { get; set; }

        [Required]
        [MaxLength(5)]
        [Column("TypePrefixCode")]
        public string TypePrefixCode { get; set; }
    }
}
