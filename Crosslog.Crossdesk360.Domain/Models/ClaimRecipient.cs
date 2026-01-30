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
    [Table(AppConsts.Tables.ClaimRecipient)]
    public class ClaimRecipient
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ClaimRecipientId")]
        public int ClaimRecipientId { get; set; }

        [ForeignKey("Customer")]
        [Column("CustomerId")]
        public int? CustomerId { get; set; }

        [Column("BrandId")]
        public int? BrandId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("Label")]
        public string Label { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        [EmailAddress]
        [Column("Email")]
        public string Email { get; set; } = string.Empty;
        public virtual Customer? Customer { get; set; }
    }
}
