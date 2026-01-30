namespace Crosslog.Crossdesk360.Application.Features.Preparation.LoadRafaleContent
{
    public class LoadRafaleContentResult
    {
        public List<RafaleQueryResult> RafaleQueryResult { get; set; }
        public List<string> ReprintResult { get; set; }
    }
    public class RafaleQueryResult
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string StateCode { get; set; }
        public string StateLabel { get; set; }
        public string CarrierCode { get; set; }
        public string CarrierName { get; set; }
        public string? Comment { get; set; }
        public int DocumentPrinted { get; set; }
        public string? MsgGift { get; set; }
        public string? MsgBusiness { get; set; }
        public decimal TotalOrder { get; set; }
        public string? CorporateName { get; set; }
        public string LastName { get; set; }
        public string ZipCode { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public DateTime? OrderDate { get; set; }
        public decimal? Gauge { get; set; }
        public int? LockCode { get; set; }
    }
}
