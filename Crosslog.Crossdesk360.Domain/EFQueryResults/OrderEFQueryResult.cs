namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class OrderEFQueryResult
    {
        public int? LockCode { get; set; }
        public int OrderId { get; set; }
        public string? ExternalNumber { get; set; }
        public string? CarrierCode { get; set; }
        public string? OrderNumber { get; set; }
        public string? OrderNumberMother { get; set; }
        public string? StateCode { get; set; }
        public string? BrandCode { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public DateTime? RunLogisticDate { get; set; }

        public decimal TotalOrder { get; set; }
        public decimal CodAmount { get; set; }
        public string? Currency { get; set; }
        public string? SaleCode { get; set; }
        public string? ZipCode { get; set; }
        public string? LastName { get; set; }
        public decimal Gauge { get; set; }
        public string? CorporateName { get; set; }
        public bool DocumentPrinted { get; set; }
        public TimeSpan? OrderTime { get; set; }
        public string? Comment { get; set; }
        public string? MsgGift { get; set; }
        public string? MsgBusiness { get; set; }
        public bool PartialExpedition { get; set; }
        public string? ParameterValue { get; set; }
        public string? CarrierName { get; set; }
        public string? OrderState { get; set; }
    }

}
