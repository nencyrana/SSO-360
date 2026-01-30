using System.ComponentModel.DataAnnotations;

namespace Crosslog.Crossdesk360.Domain.Models
{
    public class OrderReturnProductQuality
    {
        [Key]
        public int OrderReturnProductQualityId { get; set; }
        public int CustomerId { get; set; }
        public string Code { get; set; }
        public string Label { get; set; }
        public string TreatmentCode { get; set; }
    }
}
