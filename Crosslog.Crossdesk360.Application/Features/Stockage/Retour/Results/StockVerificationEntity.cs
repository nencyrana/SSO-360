namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results
{
    public class StockVerificationResult
    {
        #region Propriété
        public int StockVerificationId { get; set; }
        public int InventoryRetailId { get; set; }
        public int CustomerId { get; set; }
        public int GroupNumber { get; set; }
        public int? LocationId { get; set; }
        public string Location { get; set; }
        public string ProductCode { get; set; }
        public string ExternalCode { get; set; }
        public string BarCode { get; set; }
        public string BarCodeInternal { get; set; }
        public int? Quantity { get; set; }
        public int? QuantityReal { get; set; }
        public int Type { get; set; }
        public string Login { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime FinishedDate { get; set; }
        public int State { get; set; }
        #endregion

        #region Constructeur
        public StockVerificationResult()
        {
        }
        #endregion
    }

}
