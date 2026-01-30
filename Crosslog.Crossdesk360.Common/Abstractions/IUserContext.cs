namespace Crosslog.Crossdesk360.Common.Abstractions
{
    public interface IUserContext
    {
        bool IsAuthenticated { get; }

        int UserId { get; }

        string Email { get; }

        string UserName { get; }

        string UserFullName { get; }

        DateTime? ExpirationTime { get; }

        string AccessToken { get; }

        string RefreshToken { get; }

        string Language { get; }
        string PrinterParcelName { get; }
        string PrinterDocumentName { get; }
        string PrinterSpecialName { get; }

        int CustomerId { get; }
        int DefaultCustomerId { get; }
        Guid CustomerGuid { get; }
        public bool IsSuperAdmin { get; }

        List<string> UserRoles { get; }
        bool HasRole(string name, int? customerId = null);
        string SelectedApplication { get; }
        bool HasPermission(string name, int? customerId = null);
        List<string> GetRoles(int? customerId = null);
        List<string> Permissions { get; }
        List<string> GetPermission(int? customerId = null);

    }
}
