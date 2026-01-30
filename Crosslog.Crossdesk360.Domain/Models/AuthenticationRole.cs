using System.ComponentModel.DataAnnotations;

namespace Crosslog.Crossdesk360.Domain.Models
{
    public class AuthenticationRole
    {
        [Key]
        public int AuthenticationRoleId { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }

        public ICollection<AuthenticationUserRole> AuthenticationUserRole { get; set; }
    }
}
