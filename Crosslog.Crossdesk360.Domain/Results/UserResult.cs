namespace Crosslog.Crossdesk360.Domain.Results
{
    public record GetUsersResponse
    {
        public int Count { get; set; }
        public List<UsersListResponse> Users { get; set; }
    }

    public record UsersListResponse
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string? CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string? Language { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public bool LockoutEnabled { get; set; }

        public List<GetAllRolesResult> Roles { get; set; }
        public List<CustomersResults> Customers { get; set; }
    }
    public class GetAllRolesResult
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
    public class CustomersResults
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public int CustomerType { get; set; }
        public bool? IsActive { get; set; }
    }
}
