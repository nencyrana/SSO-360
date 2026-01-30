using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.AuthenticationUserBrand)]
    public class AuthenticationUserBrand
    {
        public int AuthenticationUserBrandId { get; set; }
        public int AuthenticationUserId { get; set; }
        public int BrandId { get; set; }
        [ForeignKey(nameof(BrandId))]
        public Brand Brand { get; set; }
    }
}
