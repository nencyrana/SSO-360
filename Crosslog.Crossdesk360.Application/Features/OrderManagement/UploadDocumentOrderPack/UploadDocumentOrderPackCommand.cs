using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadDocumentOrderPack
{
    public class UploadDocumentOrderPackCommand: IRequest<Result>
    {
        public int OrderId { get; set; }
        public int PackId { get; set; }
        public int? MasterPackId { get; set; }
        public IFormFile File { get; set; }
        public DocumentInstructionManagementType DocumentType { get; set; }
    }
}
