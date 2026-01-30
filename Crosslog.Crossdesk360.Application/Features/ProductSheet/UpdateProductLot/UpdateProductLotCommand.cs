using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.UpdateProductLot
{
    public class UpdateProductLotCommand : IRequest<Result>
    {
        public int ProductLotId { get; set; }
        public string ProductLotCode { get; set; } = string.Empty;
        public DateTime ProductLotDate { get; set; }
    }

}
