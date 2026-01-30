using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.StockSupport)]
    public class StockSupport
    {
        [Key]
        [Column("StockSupportId")]
        public int StockSupportId { get; set; }

        [Column("StockSupportTypeId")]
        [ForeignKey("StockSupportType")]
        public int StockSupportTypeId { get; set; }

        [Column("StockSupportStateId")]
        [ForeignKey("StockSupportState")]
        public int StockSupportStateId { get; set; }

        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; }

        [Column("CreatedLogin")]
        [MaxLength(50)]
        public string? CreatedLogin { get; set; }

        [Column("Deleted")]
        public bool Deleted { get; set; }

        [Column("LastModifLogin")]
        [MaxLength(50)]
        public string? LastModifLogin { get; set; }

        [Column("LastModifDate")]
        public DateTime? LastModifDate { get; set; }
    }
}
