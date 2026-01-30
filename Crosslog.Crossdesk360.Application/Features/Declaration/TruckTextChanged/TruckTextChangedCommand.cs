using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Declaration.TruckTextChanged
{
    public class TruckTextChangedCommand : IRequest<Result>
    {
        public string TruckTxt { get; set; } = string.Empty;
        public string TruckLicensePlateTxt { get; set; } = string.Empty;
        public string TruckLicenseSealNumberTxt { get; set; } = string.Empty;
        public string PrintName { get; set; } = string.Empty;
    }
}
