using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Features.IdentificationOrder.GetIdentificationOrders
{
    public class IdentificationOrderResult
    {
        public string OrderNumber { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.MinValue;
        public string State { get; set; } = string.Empty;
        public DateTime UpdatedDate { get; set; } = DateTime.MinValue;
        public int Quantity { get; set; } = -1;
    }

    public class IdentificationOrderListResult
    {
        public List<IdentificationOrderResult> IdentificationOrderResult { get; set; }
        public List<SupplierOrderLineResult> LineResult { get; set; }
        public bool RedirectToIdentificationProduit { get; set; }
        public bool RedirectToReceptionProduit { get; set; }
    }
}
