using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.EasyColisCommunication)]
    public class EasyColisCommunication
    {
        [Key]
        public int CommunicationId { get; set; }
        public DateTime CreatedDate { get; set; }
        public short Type { get; set; }
        public string Text { get; set; }
    }
}
