using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ClaimRetail)]
    public class ClaimRetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ClaimRetailId")]
        public int ClaimRetailId { get; set; }

        [Required]
        [ForeignKey("Claim")]
        [Column("ClaimId")]
        public int ClaimId { get; set; }

        [Required]
        [Column("PackId")]
        public int PackId { get; set; }

        [Required]
        [Column("DeclaredAmount", TypeName = "decimal(8,2)")]
        public decimal DeclaredAmount { get; set; }

        [Column("CarrierAmount", TypeName = "decimal(8,2)")]
        public decimal? CarrierAmount { get; set; }

        [Column("AcceptedAmount", TypeName = "decimal(8,2)")]
        public decimal? AcceptedAmount { get; set; }

    }
}
