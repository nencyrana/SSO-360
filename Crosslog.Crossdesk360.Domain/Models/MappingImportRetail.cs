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
    [Table(AppConsts.Tables.MappingImportRetail)]
    public class MappingImportRetail
    {
        [Key]
        [Column("MappingImportRetailId")]
        public int MappingImportRetailId { get; set; }

        [Required]
        [Column("MappingImportId")]
        public int MappingImportId { get; set; }

        [Required]
        [Column("MappingFieldId")]
        public int MappingFieldId { get; set; }

        [Required]
        [MaxLength(6)]
        [Column("FieldNumber")]
        public string FieldNumber { get; set; }

        [MaxLength(40)]
        [Column("DefaultValue")]
        public string? DefaultValue { get; set; }
    }
}
