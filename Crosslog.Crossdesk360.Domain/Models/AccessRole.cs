using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.AccessRole)]
    public class AccessRole : BaseEntity
    {
        [Key]
        public int AccessRoleId { get; set; }
        public int RoleId { get; set; }
        public int AccessResourceId { get; set; }
        public int RoleAccessTypeId  { get; set; }
        public int ApplicationId  { get; set; }

        [ForeignKey(nameof(RoleId))]
        public IdentityRole<int> Role { get; set; }

        [ForeignKey(nameof(ApplicationId))]
        public Application Applications { get; set; }

        [ForeignKey(nameof(AccessResourceId))]
        public AccessResource AccessResource { get; set; }

        [ForeignKey(nameof(RoleAccessTypeId))]
        public AccessRoleType AccessType { get; set; }
    }
}
