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
    [Table("claimtype")]
    public class ClaimType
    {
        [Key]
        [Column("ClaimTypeId")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClaimTypeId { get; set; }

        [Required]
        [StringLength(15)]
        [Column("Label")]
        public string Label { get; set; }
    }
}
