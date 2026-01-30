namespace Crosslog.Crossdesk360.Application.Features.Product.GetStockMovement
{
    public class GetStockMovementResult
    {
        public int EventId
        {
            get; set;
        }
        public DateTime? MovementDate
        {
            get; set;
        }
        public string Title
        {
            get; set;
        }
        public string? Operation
        {
            get; set;
        }
        public string Login
        {
            get; set;
        }
        public int Quantity
        {
            get; set;
        }
        public int QuantityStock
        {
            get; set;
        }
        public string? Comment
        {
            get; set;
        }
        public string Origine//MovementId
        {
            get; set;
        }
        public string? LocationNumber
        {
            get; set;
        }
        public string? LocationNumberTarget
        {
            get; set;
        }
    }
}
