using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.AuthenticationUser)]
    public class AuthenticationUser
    {
        [Key]
        public int AuthenticationUserId { get; set; }
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int Active { get; set; }
        public int NeverTracking { get; set; } = 0;
        public DateTime CreatedDate { get; set; }
        public DateTime? ConnectionDate { get; set; }
        public string? IpAddress { get; set; }
        public int Connected { get; set; } = 0;
        public string? Url { get; set; }
        public string? UserAgent { get; set; }
        public string? IpAddressAuthorized { get; set; }
        public int ChangePassword { get; set; } = 0;
        public int PasswordNumberAttempt { get; set; } = 0;
        public string? UrlRedirection { get; set; }
        public int? LanguageId { get; set; }
        public short Skin { get; set; } = 0;
        public string? Homepage { get; set; }
        public string? Brand { get; set; }
        public int TraceWebService { get; set; } = 0;
        public int Internal { get; set; } = 0;
        public short TraceFlow { get; set; } = 1;
        public string? EstablishmentBackId { get; set; }
        public string? Token { get; set; }
        public short AgreementLevel { get; set; } = 0;

        public ICollection<AuthenticationUserRole> AuthenticationUserRole { get; set; }
        public ICollection<AuthenticationUserCustomer> AuthenticationUserCustomers { get; set; }
        public ICollection<Order> Order { get; set; }
    }
}
