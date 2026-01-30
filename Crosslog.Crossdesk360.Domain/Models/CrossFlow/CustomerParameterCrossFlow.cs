using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models.CrossFlow
{
    [Table(AppConsts.Tables.CustomerParameter, Schema = AppConsts.Schema.Dbo)]
    public class CustomerParameterCrossFlow
    {
        [Key]
        public Guid CustomerParameterId { get; set; }

        [Required]
        [StringLength(25)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}