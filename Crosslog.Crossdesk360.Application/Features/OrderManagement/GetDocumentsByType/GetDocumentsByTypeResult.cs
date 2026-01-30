using static Crosslog.Crossdesk360.Domain.Results.OrderManagementResult;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetDocumentsByType
{
    public class GetDocumentsByTypeResult
    {
        public List<DocumentsManagementGridResult>? OrderDocuments { get; set; }
        public List<DocumentsManagementGridResult>? PackDocuments { get; set; }
        public List<DocumentsManagementGridResult>? PalletDocuments { get; set; }
        public List<DocumentsManagementGridResult>? Pallets { get; set; }
        public List<DocumentsManagementGridResult>? PackDocumentsGlobal { get; set; }
        public List<DocumentsManagementGridResult>? PalletDocumentsGlobal { get; set; }
    }
}
