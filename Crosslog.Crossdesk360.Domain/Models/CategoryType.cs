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
    [Table(AppConsts.Tables.CategoryType)]
    public class CategoryType
    {
        [Key]
        [Column("CategoryTypeId")]
        public int CategoryTypeId { get; set; }

        [Required]
        [Column("Code")]
        public int Code { get; set; }

        [Required]
        [Column("Name", TypeName = "varchar(50)")]
        [MaxLength(50)]
        public string Name { get; set; }
    }

}
