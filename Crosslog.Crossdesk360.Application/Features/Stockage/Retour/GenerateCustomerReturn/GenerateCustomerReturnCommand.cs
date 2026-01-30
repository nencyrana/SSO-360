using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GenerateCustomerReturn
{
    public class GenerateCustomerReturnCommand : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public int? OrderReturnId { get; set; } = 0;
        public bool OrderReturnRequired { get; set; }
    }
}
