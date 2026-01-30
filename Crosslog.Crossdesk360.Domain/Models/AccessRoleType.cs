using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.RoleAccessType)]
    public class AccessRoleType
    {
        [Key]
        public int AccessRoleTypeId { get; set; }
        public RoleAccessTypes AccessTypes { get; set; }
    }
}
