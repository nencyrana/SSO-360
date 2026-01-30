namespace Crosslog.Crossdesk360.Application.Features.Product.GetStockMovementExport
{
    public class GetStockMovementExportResult
    {
        public string ProductCode
        {
            get; set;
        }
        public string ProductName
        {
            get; set;
        }
        public string Titre
        {
            get; set;
        }
        public string? Operation
        {
            get; set;
        }
        public int QuantityMovement
        {
            get; set;
        }
        public int QuantityStock
        {
            get; set;
        }
        public DateTime Date
        {
            get; set;
        }
        public string MovementId
        {
            get; set;
        }
    }
}
