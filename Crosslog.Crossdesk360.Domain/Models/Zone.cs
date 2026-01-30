using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Zone)]
    public class Zone
    {
        [Key]
        public int ZoneId { get; set; }
        public string Label { get; set; }
    }
}
