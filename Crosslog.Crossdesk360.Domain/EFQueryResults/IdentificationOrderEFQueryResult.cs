namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class IdentificationOrderEFQueryResult
    {
        public string OrderNumber { get; set; }
        public string SupplierName { get; set; }
        public string State { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
    
    public class IdentificationOrderStateEFQueryResult
    {
        public int State { get; set; }
        public int CustomerId { get; set; }
    }
    public class IdentificationOrderCustomerIdEFQueryResult
    {
        public int CustomerId { get; set; }
    }

    public class OrderLineDtoEFQueryResult
    {
        public int ProductId { get; set; }
        public string? ProductCode { get; set; }
        public int Quantity { get; set; }
        public int CurrentQuantity { get; set; }
    }

}
