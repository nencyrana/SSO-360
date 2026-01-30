namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class PreTriResults
    {
        public class ProductFoundResult
        {
            public string? ProductCode { get; set; }
            public int SortedInitialQuantity { get; set; }
        }
        public class UpdateOrderLineReservedQuantityCommand
        {
            public int? CustomerId { get; set; }
            public string? OrderNumber { get; set; }
            public string? ProductCode { get; set; }
            public int SortedInitialQuantity { get; set; }
        }
        public class GetProductMissingResult
        {
            public string? ProductCode { get; set; }
            public int? QuantityMissing { get; set; }
        }
        public class GetBurstGlobalAllStateResult
        {
            public int? BurstGlobalId { get; set; }
            public string? OrderNumber { get; set; }
            public string? ProductCode { get; set; }
            public int? State { get; set; }
        }
        public class GetProductRejectedResult
        {
            public int? ProductCode { get; set; }
            public int? Count { get; set; }

        }
        public class SendMailCommand
        {
            public int CustomerId { get; set; }
            public string? OrderMissing { get; set; }
            public string? ProductRejected { get; set; }
            public string? CustomerCode { get; set; }
        }
    }
}
