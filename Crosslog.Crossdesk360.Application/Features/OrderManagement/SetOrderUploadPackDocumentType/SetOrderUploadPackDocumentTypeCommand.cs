using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderUploadPackDocumentType
{
    public class SetOrderUploadPackDocumentTypeCommand : IRequest<Result>
    {
        public int OrderId { get; set; }
        public DocumentInstructionManagementType DocumentManagementType { get; set; }
        public int UploadPackDocumentType { get; set; }
    }
}
