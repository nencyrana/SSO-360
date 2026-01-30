using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Application)]
    public class Application
    {
        [Key]
        public int ApplicationId { get; set; }
        public string Name { get; set; }
        public string Identifier { get; set; }
        public string Icon { get; set; }
        public string BaseUrl { get; set; }
        public string Position { get; set; }
        public int Order { get; set; }

        public ICollection<LocalizationLabel> LocalizationLabel { get; set; }
        public ICollection<AccessRole> AccessRole { get; set; }
    }

}
