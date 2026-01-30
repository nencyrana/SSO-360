using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementCibleTextChanged
{
    public class HandleEmplacementCibleTextChangedCommand : IRequest<Result>
    {
        public string SourceLocation { get; set; }
        public string TargetLocation { get; set; }
        public string ProductCode { get; set; }
        public int ProductVariantCibleId { get; set; }
        public string ProductVariantCibleText { get; set; }
        public string TargetQuantity { get; set; }
        public string VariantAction { get; set; }
        public string ProductVariantSource { get; set; }
        
    }
}
