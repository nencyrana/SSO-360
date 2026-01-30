using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.ProductCodeTextChangeProductVerify
{
    public class ProductCodeTextChangeProductVerifyQuery : IRequest<Result>
    {
        public string ProductCode { get; set; } = string.Empty;
    }

}
