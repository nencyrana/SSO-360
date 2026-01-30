using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.GetOrderStates
{
    public class GetOrderStatesForSearchQuery:IRequest<Result>
    {
        public int LanguageId { get; set; } = 1;
    }
}
