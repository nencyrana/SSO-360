using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.CreateSortingVerificationForProductCode
{
    public class CreateSortingVerificationForProductCodeCommand : IRequest<Result>
    {
        public string ProductCode { get; set; } = string.Empty;
        public int Type { get; set; }
        public int Origin { get; set; }
    }

}
