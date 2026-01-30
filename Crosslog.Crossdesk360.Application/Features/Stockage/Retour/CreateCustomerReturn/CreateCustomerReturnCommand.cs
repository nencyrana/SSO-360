using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.CreateCustomerReturn
{
    public class CreateCustomerReturnCommand : IRequest<Result>
    {
        public OrderReturnResult OrderReturnResult { get; set; } = default!;
        public int CustomerId { get; set; }
        public string Login { get; set; } = string.Empty;
    }

}
