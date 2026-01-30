using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetMapping
{
    namespace Crosslog.Crossdesk360.Application.Features.Mapping.Get
    {
        public class GetMappingQuery : IRequest<Result>
        {
            public int MappingImportId { get; set; }
        }
    }

}
