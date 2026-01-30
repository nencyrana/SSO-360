namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IOrderingGroupService
    {
        Task UpdateOrderingGroupControlRequiredAsync(int groupNumber, CancellationToken cancellationToken);
        Task<int> CreateOrderingGroupPackAsync(int groupNumber, CancellationToken cancellationToken);
    }
}
