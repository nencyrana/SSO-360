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
    [Table(AppConsts.Tables.MappingImportCarrier)]
    public class MappingImportCarrier
    {
        [Key]
        [Column("MappingImportCarrierId")]
        public int MappingImportCarrierId { get; set; }

        [Required]
        [Column("MappingImportId")]
        public int MappingImportId { get; set; }

        [Required]
        [MaxLength(40)]
        [Column("CarrierCode")]
        public string CarrierCode { get; set; }

        [Required]
        [MaxLength(40)]
        [Column("Code")]
        public string Code { get; set; }
    }
}
