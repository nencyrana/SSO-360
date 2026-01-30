using Crosslog.Crossdesk360.Application.Features.Menus.Get;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IApplicationService
    {
        Task<List<ApplicationResult>?> GetAllAsync(CancellationToken cancellationToken = default);
        Task<List<ApplicationResult>> GetApplicationAsync(CancellationToken cancellationToken = default);
    }
}
