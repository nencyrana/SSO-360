using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Product.AddUpdateMappingRecords
{
    public class AddUpdateMappingRecordsCommand : MappingImportResult, IRequest<Result>
    {
        public string Type { get; set; }
    }
}
