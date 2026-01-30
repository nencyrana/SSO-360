using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Localization.Get;
using Crosslog.Crossdesk360.Application.Features.Menus.Add;
using Crosslog.Crossdesk360.Application.Features.Menus.Delete;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using Crosslog.Crossdesk360.Application.Features.Menus.GetById;
using Crosslog.Crossdesk360.Application.Features.Menus.GetIcons;
using Crosslog.Crossdesk360.Application.Features.Menus.Update;
using Crosslog.Crossdesk360.Application.Features.Menus.UpdateProductionStatus;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Shared;
using Mapster;
using Mapsy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using MySql.Data.MySqlClient;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class MenuService(ICrossAccessRepository repository,
        ICacheService cacheService,
        IApplicationService applicationService,
        IMessageService messageService,
        IWebHostEnvironment env,
        ILocalizationService localizationService,
        IUserContext userContext) : IMenuService
    {
        public async Task<Result> GetMenusByRoleAsync(GetMenusQuery query, CancellationToken cancellationToken = default)
        {
            List<Application.Features.Localization.GetLanguage.LanguageResult> languages = await localizationService.GetLanguagesCacheAsync(cancellationToken);
            Application.Features.Localization.GetLanguage.LanguageResult? language = languages.FirstOrDefault(x => x.Code == userContext.Language);

            if (language == null) return Result.Failure(ClientErrors.LanguageNotFound);

            List<string> userRoles = userContext.UserRoles;

            List<ApplicationResult> applications = await applicationService.GetAllAsync(cancellationToken);

            List<MenuCacheResult> menus = await GetAllMenusCacheAsync(cancellationToken);

            if (query != null && !query.showAll && env.IsProduction())
            {
                menus = menus.Where(x => x.IsOnProduction).ToList();
            }
            List<MenuCacheResult> roleMenus;

            if (userContext.IsSuperAdmin)
            {
                roleMenus = menus;
            }
            else
            {
                roleMenus = menus
                .Where(x => x.Roles.Any(role => userRoles.Contains(role)))
                .ToList();
            }

            Dictionary<int, MenuCacheResult> menuMap = menus.ToDictionary(x => x.MenuId, x => x);

            HashSet<int> allAllowedMenuIds = new(roleMenus.Select(m => m.MenuId));

            foreach (MenuCacheResult menu in roleMenus)
            {
                MenuCacheResult current = menu;
                while (current.ParentId.HasValue)
                {
                    if (!allAllowedMenuIds.Contains(current.ParentId.Value))
                    {
                        allAllowedMenuIds.Add(current.ParentId.Value);
                        current = menuMap[current.ParentId.Value];
                    }
                    else break;
                }
            }

            menus = menus.Where(m => allAllowedMenuIds.Contains(m.MenuId)).ToList();

            // Build the result with the localization code
            List<MenuResult> applicationResult = applications.Select(a => new MenuResult
            {
                AppName = a.Name,
                Text = a.Name == AppConsts.MenuService.CrossDesk_360 ? AppConsts.MenuService.Administration : a.Name,
                AppId = a.ApplicationId,
                LocalizationCode = a.Identifier, // You can use other properties for app-level code if needed
                AppIdentifier = a.Identifier,
                BaseUrl = a.BaseUrl,
                Icon = a.Icon,
                Order = a.Order,
                ParentId = null,
                Path = a.Identifier == AppConsts.MenuService.Crossdesk || a.Identifier == AppConsts.MenuService.Support ? a.Identifier : (a.Identifier == AppConsts.MenuService.Crossdesk ? "/" : null),
                Children = BuildMenuHierarchy(menus.Where(x => x.ApplicationId == a.ApplicationId), language.LanguageId, a)
            }).Where(x => x.Children.Count > 0).ToList();

            return Result.Success(applicationResult);
        }

        public async Task<List<MenuCacheResult>> GetAllMenusCacheAsync(CancellationToken cancellationToken = default)
        {
            string key = AppConsts.CacheKeys.Menus + AppConsts.MenuService.Dev_;
            List<MenuCacheResult>? menus = await cacheService
                         .GetOrSetAsync<List<MenuCacheResult>>(key, async token => await GetAllMenusAsync(token)
                          , token: cancellationToken);

            await cacheService.UpdateVersionAsync(key, cancellationToken);
            return menus;
        }

        public virtual async Task<List<MenuCacheResult>> GetAllMenusAsync(CancellationToken cancellationToken = default)
        {
            List<MenuCacheResult> menusData = await repository
                            .GetQuery<Menu>()
                            .Where(x => x.IsDeleted == null || !x.IsDeleted)
                            .Include(x => x.MenuIcon)
                            .Include(x => x.LocalizationLabel)
                            .ThenInclude(x => x.Localization)
                            .Include(x => x.AccessResource)
                            .Select(m => new MenuCacheResult
                            {
                                Path = m.Path,
                                Icon = m.MenuIcon.Value,
                                Order = m.Order,
                                ParentId = m.ParentMenuId,
                                MenuId = m.MenuId,
                                ApplicationId = m.LocalizationLabel.ApplicationId,
                                Children = new List<MenuCacheResult>(),
                                Roles = m.AccessResource.AccessRole.Select(x => x.Role.Name).ToList(),
                                LocalizationCode = m.LocalizationLabel.Code,  // Get the Code instead of the Text
                                Localization = m.LocalizationLabel.Localization.Select(x => new LocalizationResult
                                {
                                    LocalizationLabelId = x.LocalizationLabelId,
                                    LanguageId = x.LanguageId,
                                    Text = x.Text,
                                }).ToList(),
                                IsOnProduction = m.IsOnProduction

                            }).ToListAsync(cancellationToken);

            return menusData;
        }

        public List<MenuResult> BuildMenuHierarchy(IEnumerable<MenuCacheResult> menus, int languageId, ApplicationResult app)
        {
            // Create a dictionary of MenuResult keyed by menu Id
            Dictionary<int, MenuResult> menuDict = menus.ToDictionary(m => m.MenuId, m => new MenuResult
            {
                Path = m.Path,
                Icon = m.Icon,
                Order = m.Order,
                AppIdentifier = app.Identifier,
                AppName = app.Name,
                AppId = app.ApplicationId,
                MenuId = m.MenuId,
                BaseUrl = app.BaseUrl,
                ParentId = m.ParentId,
                Children = new List<MenuResult>(),
                Text = m.Localization
                       .Where(x => x.LanguageId == languageId)
                       .Select(x => x.Text)
                       .FirstOrDefault() ?? string.Empty,
                LocalizationCode = m.LocalizationCode, // Use the code instead of localized text
                IsOnProduction = m.IsOnProduction
            });

            List<MenuResult> rootMenus = new List<MenuResult>();

            foreach (MenuCacheResult menu in menus)
            {
                // If the menu has no parent, it's a root menu
                if (menu.ParentId == null)
                {
                    rootMenus.Add(menuDict[menu.MenuId]);
                }
                else if (menuDict.TryGetValue(menu.ParentId.Value, out MenuResult? parentMenu))
                {
                    // Add the menu to its parent's children
                    parentMenu.Children.Add(menuDict[menu.MenuId]);
                }
            }

            // Return the root menus, ordered by the 'Order' property
            return rootMenus.OrderBy(m => m.Order).ToList();
        }

        public async Task<int?> AddMenuAsync(AddMenuCommand command, CancellationToken cancellationToken = default)
        {
            int? menuId = await repository.ExecuteInTransactionAsync<int?>(async () =>
            {
                AccessResource accessResource = new AccessResource
                {
                    AccessResourceGuid = Guid.NewGuid().ToString()
                };

                await repository.AddAsync(accessResource, cancellationToken: cancellationToken);

                if (command.ParentId.HasValue)
                {
                    bool parentExists = await repository
                        .GetQuery<Menu>()
                        .AnyAsync(m => m.MenuId == command.ParentId, cancellationToken);

                    if (!parentExists)
                    {
                        return null;
                    }
                }

                bool isExits = await repository.GetQuery<Menu>()
                                .Where(x => x.Path.Equals(command.Path) && x.LocalizationLabel.ApplicationId == command.AppId)
                                .AnyAsync(cancellationToken);

                if (isExits) return null;

                int nextOrder = await GetNextOrder(command.ParentId, command.AppId, cancellationToken);

                Menu menu = new Menu
                {
                    Path = command.Path,
                    ParentMenuId = command.ParentId,
                    Order = nextOrder,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userContext.UserId,
                    IsDeleted = false,
                    MenuIconId = command.MenuIconId,
                    AccessResourceId = accessResource.AccessResourceId,
                    LocalizationLabelId = command.LocalizationLabelId,
                    IsOnProduction = command.IsOnProduction
                };

                await repository.AddAsync(menu);

                return menu.MenuId;
            }, cancellationToken);

            if (menuId.HasValue)
            {
                List<MenuCacheResult> cachedLocalizations = await GetAllMenusAsync(cancellationToken);

                await cacheService.SetAsync(AppConsts.CacheKeys.Menus, cachedLocalizations, cancellationToken);
                await cacheService.UpdateVersionAsync(AppConsts.CacheKeys.Menus, cancellationToken);
            }
            return menuId;
        }

        public async Task<bool> UpdateMenuAsync(UpdateMenuCommand command, CancellationToken cancellationToken = default)
        {
            Menu? menu = await repository.GetQuery<Menu>()
                    .FirstOrDefaultAsync(m => m.MenuId == command.MenuId && !m.IsDeleted, cancellationToken);

            if (menu == null)
            {
                return false;
            }

            if (command.ParentId.HasValue)
            {
                bool parentExists = await repository
                    .GetQuery<Menu>()
                    .AnyAsync(m => m.MenuId == command.ParentId && !m.IsDeleted, cancellationToken);

                if (!parentExists)
                {
                    return false;
                }
            }

            menu.Path = command.Path ?? menu.Path;
            menu.ParentMenuId = command.ParentId;
            menu.MenuIconId = command.MenuIconId ?? menu.MenuIconId;
            menu.LocalizationLabelId = command.LocalizationLabelId ?? menu.LocalizationLabelId;
            menu.ModifiedAt = DateTime.Now;
            menu.ModifiedBy = userContext.UserId;
            menu.IsOnProduction = command.IsOnProduction;

            await repository.UpdateAsync(menu, cancellationToken: cancellationToken);
            List<MenuCacheResult> cachedLocalizations = await GetAllMenusAsync(cancellationToken);

            await cacheService.SetAsync(AppConsts.CacheKeys.Menus + AppConsts.MenuService.Dev_, cachedLocalizations, cancellationToken);
            await cacheService.UpdateVersionAsync(AppConsts.CacheKeys.Menus + AppConsts.MenuService.Dev_, cancellationToken);
            return true;
        }

        public async Task<bool> DeleteMenuAsync(DeleteMenuCommand command, CancellationToken cancellationToken = default)
        {
            Menu? menu = await repository.GetQuery<Menu>()
       .FirstOrDefaultAsync(m => m.MenuId == command.MenuId && !m.IsDeleted, cancellationToken);

            if (menu == null)
            {
                return false;
            }

            menu.IsDeleted = true;
            menu.ModifiedAt = DateTime.Now;
            menu.ModifiedBy = userContext.UserId;

            await repository.UpdateAsync(menu, cancellationToken: cancellationToken);
            List<MenuCacheResult> cachedLocalizations = await GetAllMenusAsync(cancellationToken);

            await cacheService.SetAsync(AppConsts.CacheKeys.Menus + AppConsts.MenuService.Dev_, cachedLocalizations, cancellationToken);
            await cacheService.UpdateVersionAsync(AppConsts.CacheKeys.Menus + AppConsts.MenuService.Dev_, cancellationToken);
            return true;
        }
        public async Task<GetMenuByIdResult> GetMenuByIdAsync(GetMenuByIdQuery query, CancellationToken cancellationToken = default)
        {
            GetMenuByIdResult? menuData = await repository
                   .GetQuery<Menu>()
                   .Where(x => x.MenuId == query.MenuId)
                   .Include(x => x.LocalizationLabel)
                   .Select(m => new GetMenuByIdResult
                   {
                       Path = m.Path,
                       IconId = m.MenuIconId,
                       Order = m.Order,
                       ParentId = m.ParentMenuId,
                       MenuId = m.MenuId,
                       ApplicationId = m.LocalizationLabel.ApplicationId,
                       LocalizationLabelId = m.LocalizationLabel.LocalizationLabelId,
                       IsOnProduction = m.IsOnProduction
                   })
                   .FirstOrDefaultAsync(cancellationToken);

            return menuData;
        }
        public async Task<List<GetMenuIconsResult>> GetMenuIconsAsync(CancellationToken cancellationToken = default)
        {
            List<MenuIcon> result = await repository.GetQuery<MenuIcon>().ToListAsync();
            return result.Adapt<List<GetMenuIconsResult>>();
        }
        public virtual async Task<int> GetNextOrder(int? parentMenuId, int appId, CancellationToken cancellationToken)
        {
            int maxOrder;
            if (parentMenuId != null)
            {
                List<int> orders = await repository
                .GetQuery<Menu>()
                .Where(m => m.ParentMenuId == parentMenuId && !m.IsDeleted)
                .Select(m => m.Order)
                .ToListAsync(cancellationToken);
                maxOrder = orders.Any() ? orders.Max() : 0;
            }
            else
            {
                List<int> orders = await repository
                    .GetQuery<Menu>()
                    .Include(x => x.LocalizationLabel)
                    .Where(x => x.LocalizationLabel.ApplicationId == appId && !x.IsDeleted)
                    .Select(x => x.Order)
                    .ToListAsync(cancellationToken);
                maxOrder = orders.Any() ? orders.Max() : 0;
            }

            return maxOrder + 1;
        }

        public async Task<Result> UpdateProductionStatusAsync(ProductionStatusCommand command, CancellationToken cancellationToken = default)
        {
            var key = AppConsts.CacheKeys.Menus + "_Dev";
            var sql = @"WITH RECURSIVE RecursiveMenu AS (
                        SELECT * 
                        FROM Menu 
                        WHERE MenuId = @MenuId
                        UNION ALL
                        SELECT m.* 
                        FROM Menu m
                        INNER JOIN RecursiveMenu rm ON m.ParentMenuId = rm.MenuId
                        )
                        SELECT * FROM RecursiveMenu;";
            var menuResult = await repository
                .GetSqlQuery<MenuEFQueryResult>(sql, new MySqlParameter("MenuId", command.MenuId))
                .ToListAsync(cancellationToken);

            var menus = menuResult.AdaptTo<List<Menu>>();

            if (menus.Count == 0)
            {
                var errorMessage = await messageService.GetErrorMessage(ClientErrors.NotFound, cancellationToken);
                errorMessage = errorMessage with
                {
                    Description = errorMessage.Description.Replace("{name}", "Menu", StringComparison.InvariantCulture)
                };
                return Result.Failure(errorMessage);
            }

            menus.ForEach(x => x.IsOnProduction = command.IsOnProduction);

            await repository.UpdateRangeAsync(menus, cancellationToken: cancellationToken);

            List<MenuCacheResult> cachedLocalizations = await GetAllMenusAsync(cancellationToken);
            await cacheService.SetAsync(key, cachedLocalizations, cancellationToken);
            await cacheService.UpdateVersionAsync(key, cancellationToken);
            return Result.Success();
        }
    }

}
