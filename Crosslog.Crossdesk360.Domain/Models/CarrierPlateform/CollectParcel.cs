using System.ComponentModel.DataAnnotations;

namespace Crosslog.Crossdesk360.Domain.Models.CarrierPlateform
{
    public class CollectParcel
    {
        [Key]
        public Guid CollectParcelId { get; set; }
        public Guid CustomerId { get; set; }
        public required string CollectNumber { get; set; }
        public required string TrackingNumber { get; set; }
        public Guid DocumentId { get; set; }
        public required string DocumentFormat { get; set; }
    }
}
