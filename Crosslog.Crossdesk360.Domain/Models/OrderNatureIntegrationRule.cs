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
    [Table(AppConsts.Tables.OrderNatureIntegrationRule)]
    public class OrderNatureIntegrationRule
    {
        [Key]
        [Column("OrderNatureIntegrationRuleId")]
        public int OrderNatureIntegrationRuleId { get; set; }

        [Required]
        [Column("OrderNatureId")]
        public int OrderNatureId { get; set; }

        [Required]
        [Column("IntegrationRuleId")]
        public int IntegrationRuleId { get; set; }

        [Required]
        [Column("Serie")]
        public int Serie { get; set; }

        [Required]
        [MaxLength(5)]
        [Column("Operator", TypeName = "varchar(5)")]
        public string Operator { get; set; }

        [Required]
        [MaxLength(500)]
        [Column("Value", TypeName = "varchar(500)")]
        public string Value { get; set; } 
        [Required]
        [Column("Exclusif")]
        public short Exclusif { get; set; }
    }
}
