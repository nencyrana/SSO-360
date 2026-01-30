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
    [Table(AppConsts.Tables.BillingAddress)]
    public class BillingAddress
    {
        [Key]
        [Column("BillingAddressId")]
        public int BillingAddressId { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("CustomerNumber")]
        public string CustomerNumber { get; set; } 

        [Required]
        [StringLength(20)]
        [Column("OrderNumber")]
        public string OrderNumber { get; set; } 

        [StringLength(50)]
        [Column("LastName")]
        public string? LastName { get; set; }

        [StringLength(35)]
        [Column("FirstName")]
        public string? FirstName { get; set; }

        [StringLength(40)]
        [Column("Address1")]
        public string? Address1 { get; set; }

        [StringLength(40)]
        [Column("Address2")]
        public string? Address2 { get; set; }

        [StringLength(40)]
        [Column("Address3")]
        public string? Address3 { get; set; }

        [StringLength(20)]
        [Column("ZipCode")]
        public string? ZipCode { get; set; }

        [StringLength(35)]
        [Column("City")]
        public string? City { get; set; }

        [StringLength(30)]
        [Column("Country")]
        public string? Country { get; set; }

        [StringLength(50)]
        [Column("Phone1")]
        public string? Phone1 { get; set; }

        [StringLength(50)]
        [Column("Phone2")]
        public string? Phone2 { get; set; }

        [StringLength(50)]
        [Column("Phone3")]
        public string? Phone3 { get; set; }

        [StringLength(80)]
        [Column("Email")]
        public string? Email { get; set; }

        [StringLength(40)]
        [Column("Province")]
        public string? Province { get; set; }

        [StringLength(50)]
        [Column("CorporateName")]
        public string? CorporateName { get; set; }

        [StringLength(50)]
        [Column("MobilePhone")]
        public string? MobilePhone { get; set; }
    }
}
