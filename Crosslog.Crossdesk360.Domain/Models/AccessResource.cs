using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.AccessResource)]
    public class AccessResource
    {
        [Key]
        public int AccessResourceId { get; set; }
        public string? AccessResourceGuid { get; set; }
        public ICollection<Menu> Menus { get; set; }
        public ICollection<AccessRole> AccessRole { get; set; }
    }
}
