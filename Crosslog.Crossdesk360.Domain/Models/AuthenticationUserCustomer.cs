using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.AuthenticationUserCustomer)]
    public class AuthenticationUserCustomer
    {
        [Key]
        public int AuthenticationUserCustomerId { get; set; }
        public int AuthenticationUserId { get; set; }
        public int CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public Customer Customer { get; set; }

        [ForeignKey(nameof(AuthenticationUserId))]
        public AuthenticationUser AuthenticationUser { get; set; }
    }
}
