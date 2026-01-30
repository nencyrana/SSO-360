namespace Crosslog.Crossdesk360.Application.Abstractions.OrderServices
{
    public interface IOrderBoxService
    {
        Task<string> GetBoxNumberAsync(int customerId, string orderNumber, CancellationToken ctx);
        Task TryUpdateBoxControlStateAsync(string orderNumber, int customerId, int controlState, CancellationToken ctx = default);
        Task UpdateBoxStateAsync(string orderNumber, int customerId, int state, CancellationToken cancellationToken = default);
        Task CreateOrderBoxAsync(int customerId, string boxNumber, string orderNumber, CancellationToken ctx = default);
        Task<bool> IsThisBoxUsedForOtherOrdersAsync(int customerId, string orderNumber, CancellationToken cancellationToken);
        Task UpdateBoxControlStateAsync(string orderNumber, int customerId, string boxNumber, int controlState, string login, CancellationToken cancellationToken = default);
    }
}
