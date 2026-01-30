using Crosslog.Crossdesk360.Application.Features.Menus.Add;
using Crosslog.Crossdesk360.Application.Features.Menus.Delete;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using Crosslog.Crossdesk360.Application.Features.Menus.GetById;
using Crosslog.Crossdesk360.Application.Features.Menus.GetIcons;
using Crosslog.Crossdesk360.Application.Features.Menus.Update;
using Crosslog.Crossdesk360.Application.Features.Menus.UpdateProductionStatus;
using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IMenuService
    {
        Task<Result> GetMenusByRoleAsync(GetMenusQuery query, CancellationToken cancellationToken = default);
        Task<List<MenuCacheResult>> GetAllMenusAsync(CancellationToken cancellationToken = default);
        List<MenuResult> BuildMenuHierarchy(IEnumerable<MenuCacheResult> menus, int languageId, ApplicationResult app);
        Task<int?> AddMenuAsync(AddMenuCommand command, CancellationToken cancellationToken = default);
        Task<bool> UpdateMenuAsync(UpdateMenuCommand command, CancellationToken cancellationToken = default);
        Task<bool> DeleteMenuAsync(DeleteMenuCommand command, CancellationToken cancellationToken = default);
        Task<GetMenuByIdResult> GetMenuByIdAsync(GetMenuByIdQuery query, CancellationToken cancellationToken = default);
        Task<List<GetMenuIconsResult>> GetMenuIconsAsync(CancellationToken cancellationToken = default);
        Task<int> GetNextOrder(int? parentMenuId, int appId, CancellationToken cancellationToken = default);
        Task<Result> UpdateProductionStatusAsync(ProductionStatusCommand command, CancellationToken cancellationToken = default);
    }
}
