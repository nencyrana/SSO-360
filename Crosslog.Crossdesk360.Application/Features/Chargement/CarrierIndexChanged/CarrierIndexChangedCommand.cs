using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Chargement.CarrierIndexChanged
{
    public class CarrierIndexChangedCommand : IRequest<Result>
    {
        public int WarehouseId { get; set; }
        public string CarrierText { get; set; } = string.Empty;
    }
}
