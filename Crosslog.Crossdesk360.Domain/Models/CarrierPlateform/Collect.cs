using System.ComponentModel.DataAnnotations;

namespace Crosslog.Crossdesk360.Domain.Models.CarrierPlateform
{
    public class Collect
    {
        [Key]
        public Guid CollectId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid RequestId { get; set; }
        public short State { get; set; }
        public short CancelAttempt { get; set; }
        [MaxLength(50)]
        public string? CollectNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [MaxLength(4)]
        public required string CarrierServiceCode { get; set; }
        public short Quantity { get; set; }
        public decimal Weight { get; set; }
        public short Type { get; set; }
        [MaxLength(50)]
        public required string ContactName { get; set; }
        [MaxLength(50)]
        public required string CompanyName { get; set; }
        [MaxLength(40)]
        public required string Address1 { get; set; }
        [MaxLength(40)]
        public required string Address2 { get; set; }
        [MaxLength(40)]
        public required string Address3 { get; set; }
        [MaxLength(10)]
        public required string? ZipCode { get; set; }
        [MaxLength(50)]
        public required string City { get; set; }
        [MaxLength(2)]
        public required string CountryCode { get; set; }
        [MaxLength(20)]
        public required string PhoneNumber { get; set; }
        public Guid? BrandId { get; set; }
        public Guid? UserId { get; set; }
        [MaxLength(50)]
        public string? SpecialInstruction { get; set; }
    }
}
