using Microsoft.AspNetCore.Identity;

namespace Crosslog.Crossdesk360.Domain.Models
{
	public class ApplicationUser : IdentityUser<int>
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string? CountryCode { get; set; }
		public Guid? InvitationId { get; set; }
        public int? CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? CreatedAt { get; set; } 
        public DateTime? ModifiedAt { get; set; } 
        public bool IsDeleted { get; set; }

    }
}
