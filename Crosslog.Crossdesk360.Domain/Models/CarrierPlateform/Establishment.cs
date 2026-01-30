using System.ComponentModel.DataAnnotations;

namespace Crosslog.Crossdesk360.Domain.Models.CarrierPlateform
{
    public class Establishment
    {
        [Key]
        public Guid EstablishmentId { get; set; }
        [MaxLength(50)]
        public string Name { get; set; } = null!;
        [MaxLength(40)]
        public string Address1 { get; set; } = null!;
        [MaxLength(40)]
        public string? Address2 { get; set; } = null!;
        [MaxLength(40)]
        public string? Address3 { get; set; }
        [MaxLength(10)]
        public string PostalCode { get; set; } = null!;
        [MaxLength(50)]
        public string City { get; set; } = null!;
        public string? State { get; set; }
        public Guid CountryId { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ContactName { get; set; }
        public string? PickupClosingTime { get; set; }
        public short? PickupResidentialType { get; set; }
        public short? PickupFloor { get; set; }
        public string? PickupIndication { get; set; }
        public string? Mail { get; set; }
    }
}
