using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class OrderManagementRequest
    {
        public class UploadInstructionDocumentRequest
        {
            public byte[] Bytes { get; set; }
            public string FileName { get; set; }
            public int CustomerId { get; set; }
            public string DocumentType { get; set; }
            public int? OrderId { get; set; }
            public int? OrderGroupingId { get; set; }
            public bool UpdateOrders { get; set; } = false;
            public int? MasterPackId { get; set; }
            public int? PackId { get; set; }
        }
    }
}
