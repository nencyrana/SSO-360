using MediatR;
using System;
using System.Collections.Generic;
using Crosslog.Crossdesk360.Common.Shared;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Product.AddProductVariant
{
    public class AddProductVariantCommand : IRequest<Result>
    {
        public string ProductCode { get; set; }
        public string ProductVariantCode { get; set; }
        public string ProductVariantLabel { get; set; }
        public int Quantity { get; set; }
    }
}
