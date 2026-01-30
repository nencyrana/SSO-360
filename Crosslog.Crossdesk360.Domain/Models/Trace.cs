using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Trace)]
    public class Trace
    {
        public int TraceId { get; set; }
        public int CustomerId { get; set; }
        public int Type { get; set; }
        public int Action { get; set; }
        public string Code { get; set; } = string.Empty;
        public int State { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int Error { get; set; } = 0;
        public DateTime CreatedDate { get; set; }
        public string CreatedLogin { get; set; } = string.Empty;
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedLogin { get; set; }
        public int UpdatedCount { get; set; } = 0;
    }
}
