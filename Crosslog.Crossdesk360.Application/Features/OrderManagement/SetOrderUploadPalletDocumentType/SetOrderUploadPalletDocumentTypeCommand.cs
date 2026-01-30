using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderUploadPalletDocumentType
{
    public class SetOrderUploadPalletDocumentTypeCommand: IRequest<Result>
    {
        public int OrderGroupingId { get; set; }
        public int UploadPalletDocumentType { get; set; }
        public DocumentInstructionManagementType DocumentManagementType { get; set; }
    }
}
