using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class OrderLineEFQueryResult
    {
        public int OrderLineId { get; set; }
        public int ProductId { get; set; }

        public string? Code { get; set; }
        public string? BarCode { get; set; }
        public string? Label { get; set; }

        public string? ProductType { get; set; }  // Assuming 'product.Type' is a string (could be an enum string)
        public string? ExternalCode { get; set; }

        public decimal UnitPriceTTC { get; set; }
        public decimal? DiscountedUnitPriceTTC { get; set; }

        public decimal UnitWeight { get; set; }

        public int Serial { get; set; }                // ✅ Reverted to int (original query shows int)
        public int LotManaged { get; set; }

        public string? CustomsNomenclature { get; set; }
        public string? Nature { get; set; }             // Comes from `productnature.Label` — should be string

        public int CodeTVA { get; set; }               // ✅ Reverted to int (used in JOIN, so it's numeric)
        public decimal? TvaRate { get; set; }

        public string? OriginCountry { get; set; }

        public int InitialQuantity { get; set; }
        public int SentQuantity { get; set; }
        public int Quantity { get; set; }
        public int ReturnQuantity { get; set; }

        public decimal Price { get; set; }
        public string? Instruction { get; set; }

        public int ReservedQuantity { get; set; }
    }

}
