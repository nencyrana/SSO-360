using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.TracingGenericType)]
    public class TracingGenericType
    {
       [Key]
       public int TracingGenericTypeId { get; set; }
       public string Code { get; set; }
       public string Name { get; set; } 
       public int Activation {  get; set; }
    }
}
