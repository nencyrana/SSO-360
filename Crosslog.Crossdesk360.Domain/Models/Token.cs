using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Token)]
    public class Token
    {
        public int TokenId { get; set; }
        public byte TokenTypeId { get; set; }
        public int CustomerId { get; set; }
        public string? ParameterValue { get; set; }
        public string TokenValue { get; set; } = default!;
        public DateTime CreatedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

}
