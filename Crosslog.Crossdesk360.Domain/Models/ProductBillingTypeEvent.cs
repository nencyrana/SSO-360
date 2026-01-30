using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ProductBillingTypeEvent)]
    public class ProductBillingTypeEvent
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductBillingTypeEventId { get; set; }

        [Required]
        public int ProductId { get; set; }

        public int? ProductBillingTypeIdOrigin { get; set; }

        public int? ProductBillingTypeIdTarget { get; set; }

        [Required]
        public int AuthenticationUserId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }
    }
}
