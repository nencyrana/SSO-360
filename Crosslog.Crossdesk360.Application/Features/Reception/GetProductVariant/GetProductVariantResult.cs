using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetProductVariant
{
    public class GetProductVariantResult
    {
        public int ProductVariantId { get; set; }
        public int CustomerId { get; set; }
        public string ProductCode { get; set; }
        public string Code { get; set; }
        public string Label { get; set; }
        public int Quantity { get; set; }
        public Int64 QuantityRank { get; set; }
        public ProductVariantType VariantType
        {
            get
            {
                if (QuantityRank < 0)
                {
                    return ProductVariantType.UVC;
                }
                else if (QuantityRank > 1)
                {
                    return ProductVariantType.SPCB;
                }
                else if (QuantityRank == 1)
                {
                    return ProductVariantType.PCB;
                }

                return ProductVariantType.None;
            }
        }
        public int? AvailableQuantity { get; set; }
        public int SuggestedQuantity { get; set; }
        public int PickedQuantity { get; set; }
    }
}
