using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.ProductCodeTextChangeProductVerify
{
    public class ProductCodeTextChangeProductVerifyResponse
    {
        public string ProductCode { get; set; } = string.Empty;
        public bool? HaveLot { get; set; }
        public List<ProductVariantResult> listProductVariantEnities { get; set; } = new List<ProductVariantResult>();
    }
}
