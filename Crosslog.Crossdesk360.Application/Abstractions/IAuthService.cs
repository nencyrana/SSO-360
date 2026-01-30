namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IAuthService
    {
        public Task<string> GetWarehouseAuthTokenAsync(CancellationToken ctx = default);
    }
}
