using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Chargement.IdentifiantTextChanged
{
    public class IdentifiantTextChangedCommand : IRequest<Result>
    {
        public int WarehouseId { get; set; }
        public string IdentifiantText { get; set; } = string.Empty;
        public string TruckText { get; set; } = string.Empty;
    }

}
