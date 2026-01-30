namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class OrderNatureEFQueryResult
    {
        public int OrderNatureId { get; set; }
        public int CustomerId { get; set; }
        public string Code { get; set; }
        public string Label { get; set; }
        public bool Active { get; set; }
        public int SerieCount { get; set; }
        public decimal Score { get; set; }
        public int? MasterOrderNatureId { get; set; }
    }
}
