using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.TriColis.UpdateMasterAirWayBillState
{
    public class UpdateMasterAirWayBillStateCommand : IRequest<Result>
    {
        public int MasterAirWayBillId { get; set; }
        public int NewState { get; set; }
        public bool SaveChanges { get; set; } = true;
    }
}
