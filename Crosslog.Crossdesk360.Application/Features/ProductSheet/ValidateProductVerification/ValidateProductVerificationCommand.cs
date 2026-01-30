using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.ValidateProductVerification
{
    public class ValidateProductVerificationCommand : IRequest<Result>
    {
        public List<StockVerificationResult> StockVerificationResult { get; set; } = new();
        public string ProductCodeText { get; set; } = string.Empty;
        public string LocationText { get; set; } = string.Empty;
        public int QuantityVariant { get; set; }
        public int ProductVariantId { get; set; }
        public int QuantityText { get; set; }
        public string LotText { get; set; } = string.Empty;
        public string? DateText { get; set; } = string.Empty;
    }
}
