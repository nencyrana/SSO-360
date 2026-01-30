namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ICustomerParameterService
    {
        Task<bool> IsModeGestionStockAsync(int customerId, CancellationToken cancellationToken);
        Task<string> GetDefaultProductCodeAsync(int customerId, CancellationToken cancellationToken);
        Task<string> GetEmailErrorIntegrationAsync(int customerId, CancellationToken cancellationToken);
        Task<bool> UseTransportPLANV2Async(int customerId, CancellationToken cancellationToken);
    }
}
