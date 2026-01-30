using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ReopenCustomerReturn
{
    public class ReopenCustomerReturnCommand : IRequest<Result>
    {
        public string ReturnNumber { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
    }

}
