using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;           
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetRetourMotifs
{
    public class GetRetourMotifQuery : IRequest<Result>
    {
        public bool GetMotiveActive { get; set; }
    }

}
