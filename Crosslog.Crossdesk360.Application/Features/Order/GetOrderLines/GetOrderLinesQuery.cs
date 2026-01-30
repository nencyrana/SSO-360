using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetOrderLines
{
    public class GetOrderLinesQuery:IRequest<Result>
    {
        public string OrderNumber {  get; set; }
    }
}
