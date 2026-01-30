using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.LoadLitige
{
    public class LoadLitigeQuery : IRequest<Result>
    {
        public string Claim { get; set; }
    }
}
