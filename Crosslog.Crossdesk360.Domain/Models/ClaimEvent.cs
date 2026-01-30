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
    [Table(AppConsts.Tables.ClaimEvent)]
    public class ClaimEvent
    {
        [Key]
        [Column("ClaimEventId")]
        public int ClaimEventId { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Required]
        [Column("ClaimId")]
        public int ClaimId { get; set; }

        [Required]
        [Column("StateCode")]
        public int StateCode { get; set; }

        [Required]
        [Column("Login")]
        [StringLength(50)]
        public string Login { get; set; } = string.Empty;

        [Column("Comment", TypeName = "text")]
        public string? Comment { get; set; }

        [Required]
        [Column("EventDate")]
        public DateTime EventDate { get; set; }

        [Required]
        [Column("Updateddate")]
        public DateTime UpdatedDate { get; set; }

        [Column("OriginOrderStateCode")]
        [StringLength(20)]
        public string? OriginOrderStateCode { get; set; }

        [Column("EmailSender")]
        [StringLength(120)]
        public string? EmailSender { get; set; }

    }
}
