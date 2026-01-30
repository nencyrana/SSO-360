using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Menu)]
    public class Menu : BaseEntity
    {
        [Key]
        public int MenuId { get; set; }
        public int LocalizationLabelId { get; set; }
        public string Path { get; set; }
        public int Order { get; set; }
        public bool IsOnProduction { get; set; }
        public int? ParentMenuId { get; set; }
        public Menu ParentMenu { get; set; }
        public int AccessResourceId { get; set; }
        public int? MenuIconId { get; set; }

        public ICollection<Menu> Children { get; set; }
        [ForeignKey(nameof(LocalizationLabelId))]
        public LocalizationLabel LocalizationLabel { get; set; }

        [ForeignKey(nameof(AccessResourceId))]
        public AccessResource AccessResource { get; set; }

        [ForeignKey(nameof(MenuIconId))]
        public MenuIcon MenuIcon { get; set; }

    }

}
