using System.ComponentModel.DataAnnotations;

namespace Crosslog.Crossdesk360.Domain.Models
{
    public class OrderReturnMotive
    {
        [Key]
        public int OrderReturnMotiveId { get; set; }
        public string Code { get; set; }
        public string Label { get; set; }
        public short Display { get; set; }
        public int DisplaySorting { get; set; }
    }
}
