using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.MenuIcon)]
    public class MenuIcon
    {
        [Key]
        public int MenuIconId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }

        public ICollection<Menu> Menus { get; set; }
    }
}
