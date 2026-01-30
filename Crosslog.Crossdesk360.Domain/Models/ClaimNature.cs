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
    [Table(AppConsts.Tables.ClaimNature)]
    public class ClaimNature
    {
        [Key]
        [Column("ClaimNatureId")]
        public int ClaimNatureId { get; set; }

        [ForeignKey("ClaimType")]
        [Column("ClaimTypeId")]
        public int? ClaimTypeId { get; set; }

        [ForeignKey("Customer")]
        [Column("CustomerId")]
        public int? CustomerId { get; set; }

        [Column("Brand")]
        [StringLength(9)]
        public string? Brand { get; set; }

        [Required]
        [Column("Code")]
        [StringLength(2)]
        public string Code { get; set; } 

        [Required]
        [Column("Label")]
        [StringLength(50)]
        public string Label { get; set; } 

        [Required]
        [Column("TreatmentCode")]
        [StringLength(3)]
        public string TreatmentCode { get; set; } 

        [Required]
        [Column("Rank")]
        public int Rank { get; set; } 

        [Required]
        [Column("PackRequired")]
        public int PackRequired { get; set; } 

        [Required]
        [Column("CommunicationEmail")]
        [StringLength(600)]
        public string CommunicationEmail { get; set; } 

        [Required]
        [Column("CommunicationLabel")]
        [StringLength(50)]
        public string CommunicationLabel { get; set; } 

        [ForeignKey("ClaimRecipient")]
        [Column("ClaimRecipientId")]
        public int? ClaimRecipientId { get; set; }

    }
}
