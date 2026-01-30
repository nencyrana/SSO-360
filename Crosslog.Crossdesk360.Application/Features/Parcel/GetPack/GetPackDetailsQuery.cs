using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Parcel.GetPack
{
    public class GetPackDetailsQuery : IRequest<Result>
    {
        public int CustomerId {  get; set; }   
    }
}
