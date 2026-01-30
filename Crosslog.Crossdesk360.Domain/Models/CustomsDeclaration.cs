using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.CustomsDeclaration)]
    public class CustomsDeclaration
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomsDeclarationId { get; set; } 
        public int CustomerId { get; set; }
        public string Number { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string Login { get; set; } = string.Empty;
    }
}
