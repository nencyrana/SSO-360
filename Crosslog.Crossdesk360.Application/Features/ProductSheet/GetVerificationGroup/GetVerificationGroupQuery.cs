using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.GetVerificationGroup
{
    public class GetVerificationGroupQuery : IRequest<Result>
    {
        public int SelectedWarhehouseId { get; set; }
        public int SelectedCustomerId { get; set; }
    }
}
