namespace Crosslog.Crossdesk360.Domain.Results
{
    public class PrinterAddressResult
    {
        public int PrinterAddressId { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public string? PrivateUrl { get; set; }
        public string Format { get; set; }
    }
}
