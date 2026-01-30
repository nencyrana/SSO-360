using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models.GlobalTools
{
    [Table(AppConsts.Tables.ShortLink)]
    public class ShortLink
    {
        public int ShortLinkId { get; set; }
        public string Code { get; set; }
        public int CustomerId { get; set; }
        public string Url { get; set; }
        public DateTime CreatedDate { get; set; }
        public short ClickCount { get; set; }
        public string? EntityId { get; set; }
    }
}
