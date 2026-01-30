namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class OrderReturnEFQueryResult
    {
        public int OrderReturnId { get; set; }
        public string? ReturnNumber { get; set; }
        public string? OrderNumber { get; set; }
        public string? MotiveCode { get; set; }
        public string? MotiveLabel { get; set; }
        public int State { get; set; }
        public string? Comment { get; set; }
        public string? CustomerEmail { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? StateLabel { get; set; }
    }
}
