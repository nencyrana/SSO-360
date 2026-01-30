using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleLotTextChangeProductVerify
{
    public class HandleLotTextChangeProductVerifyQuery : IRequest<Result>
    {
        public string LotText { get; set; } = string.Empty;
        public string? DateLotText { get; set; }
        public string ProductCode { get; set; } = string.Empty;
    }

}
