namespace Crosslog.Crossdesk360.Domain.Results
{
    public class CredentialsResult
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }
    public class UserInfoResult
    {
        public int AuthenticationUserId { get; set; }
        public string Login { get; set; }
        public string? Brand { get; set; }
        public bool TraceFlow { get; set; }
    }

    public class CustomerInfoResult : CredentialsResult
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string? CustomerEmail { get; set; }
        public int Monitoring { get; set; }
        public int CustomerType { get; set; }
        public int WarehouseId { get; set; }
        public string? ShipmentUser { get; set; }
        public string? Guid { get; set; }
        public string? ShipmentPassword { get; set; }
        public bool IsActive { get; set; }
    }

    public class CustomerParametersResult
    {
        public int CustomerParameterId { get; set; }
        public int CustomerId { get; set; }
        public string Code { get; set; }
        public string Value { get; set; }
        public string OrderNature { get; set; }
    }
}
