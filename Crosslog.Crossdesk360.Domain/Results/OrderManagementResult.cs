using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class OrderManagementResult
    {
        public class InstructionDocumentCheckResult
        {
            public bool IsAllInstructionDocumentsAttached { get; set; }
            public string PackNumbers { get; set; } = string.Empty;
            public bool IsGlobalPackFileUploaded { get; set; }
        }

        public class DocumentsManagementGridResult
        {
            public int PackId { get; set; }
            public string PackNumber { get; set; }
            public decimal? WeightEstablished { get; set; }
            public int? OrderDocumentId { get; set; }
            public Guid GuidDocumentId { get; set; }
            public string? DocumentId { get; set; }
            public int CustomerId { get; set; }
            public string OrderNumber { get; set; }
            public int IsPickupRequest { get; set; }
            public int? TemporaryPackId { get; set; }
            public int? MasterPackId { get; set; }
            public string? DocumentType { get; set; }
            public decimal PalletWeight { get; set; }
            public int PackCount { get; set; }
            public int Copies { get; set; }
            public int DocumentPrinted { get; set; }
            public string FileName { get; set; }
        }

        public class PalletInstructionDocumentsResult
        {
            public int? MasterPackId { get; set; }
            public decimal PalletWeight { get; set; }
            public long PackCount { get; set; }
            public long? OrderDocumentId { get; set; }
            public string? DocumentId { get; set; }
            public short IsPickupRequest { get; set; }
            public string? DocumentType { get; set; }
        }

    }
}
