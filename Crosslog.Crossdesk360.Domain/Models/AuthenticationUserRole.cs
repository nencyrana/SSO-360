using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    public class AuthenticationUserRole
    {
        [Key]
        public int AuthenticationUserRoleId { get; set; }
        public int AuthenticationUserId { get; set; }
        public int AuthenticationRoleId { get; set; }

        [ForeignKey(nameof(AuthenticationUserId))]
        public AuthenticationUser AuthenticationUser { get; set; }

        [ForeignKey(nameof(AuthenticationRoleId))]
        public AuthenticationRole AuthenticationRole { get; set; }
    }
}
