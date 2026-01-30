using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Order.Resend
{
    public class ResendCommand:IRequest<Result>
    {
        public List<ResendPackCommand> Packs { get; set; }
        public string OrderNumber {  get; set; }
        public string EmailTo {  get; set; }
        public string EmailCc { get; set; }
    }

    public class ResendPackCommand
    {
        public string PackNumber
        {
            get; set;
        }
        public Guid? ParcelId
        {
            get; set;
        }
    }
}
