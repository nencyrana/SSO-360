using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Menus.UpdateProductionStatus
{
    public class ProductionStatusCommand : IRequest<Result>
    {
        public int MenuId { get; set; }
        public bool IsOnProduction { get; set; }
    }
}
