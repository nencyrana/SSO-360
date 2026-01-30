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
    [Table(AppConsts.Tables.MappingField)]
    public class MappingField
    {
        [Key]
        [Column("MappingFieldId")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MappingFieldId { get; set; }

        [Required]
        [Column("Type")]
        [StringLength(255)]
        public string Type { get; set; }

        [Required]
        [Column("Name")]
        [StringLength(30)]
        public string Name { get; set; }

        [Required]
        [Column("Internal")]
        public int Internal { get; set; } 
    }
}
