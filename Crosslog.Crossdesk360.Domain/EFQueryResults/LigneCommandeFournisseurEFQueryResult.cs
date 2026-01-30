namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class LigneCommandeFournisseurEFQueryResult
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductBarCode { get; set; } = string.Empty;
        public string ProductExternalCode { get; set; } = string.Empty;
        public string ProductBarInternalCode { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
