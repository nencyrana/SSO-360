using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetDataForSubstitution
{
    public class GetDataForSubstitutionResult
    {
        public List<DropdownResult> AvailableProducts { get; set; }
        public List<ProductSubstitutionResult> ProductSubstitution { get; set; }
    }
    public class ProductSubstitutionResult
    {
        public string ProductCode
        {
            get; set;
        }
        public string OrderNumberMother
        {
            get; set;
        }
        public string OrderNumber
        {
            get; set;
        }
        public string OrderState
        {
            get; set;
        }
        public int Quantity
        {
            get; set;
        }

        public int OrderId
        {
            get; set;
        }
        public int ReservedQuantity
        {
            get; set;
        }
        public DateTime OrderDate
        {
            get; set;
        }
    }
}
