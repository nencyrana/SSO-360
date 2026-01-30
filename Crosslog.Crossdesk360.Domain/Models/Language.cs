using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Language)]
    public class Language
    {
        [Key]
        public int LanguageId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
