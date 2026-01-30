using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadDocumentOrder
{
    public class UploadDocumentOrderCommand: IRequest<Result>
    {
        public IFormFile File { get; set; }
        public int OrderId { get; set; }
        public int? OrderGroupingId { get; set; }
        public DocumentInstructionManagementType DocumentType { get; set; }
    }
}
