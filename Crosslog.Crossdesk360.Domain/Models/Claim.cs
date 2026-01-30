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
    [Table(AppConsts.Tables.Claim)]
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        public int CustomerId { get; set; }

        [Required, MaxLength(20)]
        public string OrderNumber { get; set; }

        [Required, MaxLength(2)]
        public string NatureCode { get; set; }

        public int StateCode { get; set; }//

        public string? Comment { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required, MaxLength(50)]
        public string Login { get; set; }

        public int? ClaimNumber { get; set; }

        [MaxLength(36)]
        public string? CustomerInvoiceId { get; set; }

        [MaxLength(36)]
        public string? CarrierInvoiceId { get; set; }

        [MaxLength(50)]
        public string? Designation { get; set; }

        public int? Responsability { get; set; }

        public int? ChargesShipping { get; set; }

        public int? ChargesPacking { get; set; }

        public int? ChargesReturn { get; set; }

        public int? ChargesGiftPacking { get; set; }

        public int? ChargesProductsType { get; set; }

        [Column(TypeName = "decimal(10,0)")]
        public decimal? ChargesProductsAmount { get; set; }

        public DateTime UpdatedDate { get; set; }//

        public int? UpdatedOrigin { get; set; }

        public int PastDelay { get; set; }//

        [MaxLength(30)]
        public string? PackNumber { get; set; }

        [MaxLength(25)]
        public string? TreatmentLogin { get; set; }

        public int State { get; set; }//

        [MaxLength(3)]
        public string? OrderStateCode { get; set; }

        public int? ClaimRecipientId { get; set; }

        public int? OwnerAuthenticationUserId { get; set; }

        public int? ClaimCategoryId { get; set; }

        [MaxLength(150)]
        public string? ExternalReference { get; set; }

        
    }

}
