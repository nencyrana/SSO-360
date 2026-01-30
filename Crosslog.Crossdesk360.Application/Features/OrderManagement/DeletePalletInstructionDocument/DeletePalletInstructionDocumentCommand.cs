using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.DeletePalletInstructionDocument
{
    public class DeletePalletInstructionDocumentCommand: IRequest<Result>
    {
        public int OrderGroupingId { get; set; }
        public string DocumentId { get; set; }
    }
}
