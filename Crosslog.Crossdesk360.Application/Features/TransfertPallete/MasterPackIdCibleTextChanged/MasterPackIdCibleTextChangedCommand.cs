using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.TransfertPallete.MasterPackIdCibleTextChanged
{
    public class MasterPackIdCibleTextChangedCommand : IRequest<Result>
    {
        public int MasterpackIdSource { get; set; } 
        public int MasterpackIdCible { get; set; }
    }

}
