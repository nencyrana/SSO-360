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
    [Table(AppConsts.Tables.DeliveryAddress)]
    public class DeliveryAddress
    {
        [Key]
        [Column("DeliveryAddressId")]
        public int DeliveryAddressId { get; set; }

        [Column("CustomerId")]
        public int? CustomerId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("CustomerNumber")]
        public string CustomerNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Column("OrderNumber")]
        public string OrderNumber { get; set; } = string.Empty;

        [StringLength(40)]
        [Column("Address1")]
        public string? Address1 { get; set; }

        [StringLength(35)]
        [Column("City")]
        public string? City { get; set; }

        [StringLength(20)]
        [Column("ZipCode")]
        public string? ZipCode { get; set; }

        [StringLength(50)]
        [Column("LastName")]
        public string? LastName { get; set; }

        [StringLength(35)]
        [Column("FirstName")]
        public string? FirstName { get; set; }

        [StringLength(40)]
        [Column("Address2")]
        public string? Address2 { get; set; }

        [StringLength(40)]
        [Column("Address3")]
        public string? Address3 { get; set; }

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

        [StringLength(50)]
        [Column("CorporateName")]
        public string? CorporateName { get; set; }

        [StringLength(10)]
        [Column("DoorEntryCode")]
        public string? DoorEntryCode { get; set; }

        [StringLength(10)]
        [Column("Stairwell")]
        public string? Stairwell { get; set; }

        [StringLength(10)]
        [Column("Floor")]
        public string? Floor { get; set; }

        [StringLength(25)]
        [Column("Date")]
        public string? Date { get; set; }

        [StringLength(20)]
        [Column("TimeSlot")]
        public string? TimeSlot { get; set; }

        [StringLength(255)]
        [Column("Comments")]
        public string Comments { get; set; } = string.Empty;

        [StringLength(40)]
        [Column("Province")]
        public string? Province { get; set; }

        [Column("FlagCompany")]
        public char FlagCompany { get; set; } = '0';

        [StringLength(20)]
        [Column("TourName")]
        public string? TourName { get; set; }

        [StringLength(50)]
        [Column("MobilePhone")]
        public string? MobilePhone { get; set; }

        [StringLength(10)]
        [Column("PickupPointNumber")]
        public string? PickupPointNumber { get; set; }

        [StringLength(10)]
        [Column("PickupPointNumberInitial")]
        public string? PickupPointNumberInitial { get; set; }

        [StringLength(30)]
        [Column("IdentityCardNumber")]
        public string? IdentityCardNumber { get; set; }

        [StringLength(17)]
        [Column("Siret")]
        public string? Siret { get; set; }

        [StringLength(40)]
        [Column("PickupPointAddress1")]
        public string? PickupPointAddress1 { get; set; }

        [StringLength(40)]
        [Column("PickupPointAddress2")]
        public string? PickupPointAddress2 { get; set; }

        [StringLength(20)]
        [Column("PickupPointZipCode")]
        public string? PickupPointZipCode { get; set; }

        [StringLength(35)]
        [Column("PickupPointCity")]
        public string? PickupPointCity { get; set; }

        [StringLength(30)]
        [Column("PickupPointCountry")]
        public string? PickupPointCountry { get; set; }

        [StringLength(80)]
        [Column("PickupPointName")]
        public string? PickupPointName { get; set; }
    }
}
