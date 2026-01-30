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
    [Table(AppConsts.Tables.ProductLifecycle)]
    public class ProductLifecycle
    {
        [Key]
        [Column("ProductLifecycleId")]
        public int ProductLifecycleId { get; set; }

        [Required]
        [Column("Code", TypeName = "char(1)")]
        [MaxLength(1)]
        public string Code { get; set; }

        [Required]
        [Column("Name", TypeName = "varchar(30)")]
        [MaxLength(30)]
        public string Name { get; set; }

        [Column("Comment", TypeName = "text")]
        public string? Comment { get; set; }

        [Column("Handling", TypeName = "char(3)")]
        [MaxLength(3)]
        public string? Handling { get; set; }
    }
}
