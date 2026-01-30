using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Localization.Get;
using Crosslog.Crossdesk360.Application.Features.Localization.GetLanguage;
using Crosslog.Crossdesk360.Application.Features.Menus.Add;
using Crosslog.Crossdesk360.Application.Features.Menus.Delete;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using Crosslog.Crossdesk360.Application.Features.Menus.GetById;
using Crosslog.Crossdesk360.Application.Features.Menus.GetIcons;
using Crosslog.Crossdesk360.Application.Features.Menus.Update;
using Crosslog.Crossdesk360.Cache.Abstractions;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Infrastructure.Services;
using FluentAssertions;
using MockQueryable;
using Moq;
using System.Reflection;

namespace Crosslog.Crossdesk360.Tests.ServiceTests
{
    public class MenuServiceTests
    {
        private readonly Mock<IRepositoryFactory> repositoryFactoryMock = new();
        private readonly Mock<IApplicationService> applicationServiceMock = new();
        private readonly Mock<ILocalizationService> localizationServiceMock = new();
        private readonly Mock<ICacheService> cacheServiceMock = new();
        private readonly Mock<IRepository> repositoryMock = new();
        private readonly MenuService menuService;

        public MenuServiceTests()
        {
            repositoryFactoryMock.Setup(x => x.CrossAccessRepository()).Returns(repositoryMock.Object);

            menuService = new MenuService(
                repositoryFactoryMock.Object,
                applicationServiceMock.Object,
                localizationServiceMock.Object,
                cacheServiceMock.Object
            );
        }

        [Fact]
        public async Task GetMenusByRoleAsync_ReturnsSuccessResult()
        {
            // Arrange

            repositoryFactoryMock.Setup(f => f.CrossAccessRepository()).Returns(repositoryMock.Object);

            var languageCode = "en";
            var languageId = 1;
            var userRoles = new List<string> { "Admin", "User" };

            // Set language + roles in ResourceManager
            TestHttpContextHelper.SetLanguageAndRoles(languageCode, userRoles);

            var languages = new List<LanguageResult>
    {
        new LanguageResult { LanguageId = languageId, Code = languageCode }
    };

            localizationServiceMock
                .Setup(s => s.GetLanguagesCacheAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(languages);

            var applications = new List<ApplicationResult>
    {
        new ApplicationResult
        {
            Name = "CrossDesk 360",
            ApplicationId = 1,
            Identifier = "crossdesk360",
            BaseUrl = "http://base",
            Icon = "icon",
            Order = 1
        }
    };

            applicationServiceMock
                .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(applications);

            var menus = new List<MenuCacheResult>
    {
        new MenuCacheResult
        {
            ApplicationId = 1,
            MenuId = 100,
            ParentId = null,
            Path = "/",
            Icon = "icon",
            Order = 1,
            Roles = new List<string> { "Admin" },
            LocalizationCode = "menu.code",
            Localization = new List<LocalizationResult>
            {
                new LocalizationResult
                {
                    LanguageId = languageId,
                    Text = "Dashboard"
                }
            }
        }
    };

            cacheServiceMock
                .Setup(x => x.GetOrCreateAsync<List<MenuCacheResult>>(It.IsAny<string>(), It.IsAny<Func<CancellationToken, ValueTask<List<MenuCacheResult>>>>(), null, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(menus);

            cacheServiceMock
                .Setup(x => x.UpdateVersionAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult(DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")));

            // Act
            var result = await menuService.GetMenusByRoleAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var data = Assert.IsAssignableFrom<List<MenuResult>>(result.Data);
            Assert.Single(data);
            Assert.Equal("Administration", data[0].Text); // because Name == "CrossDesk 360"
            Assert.Single(data[0].Children);
        }

        [Fact]
        public async Task GetAllMenusCacheAsync_ShouldReturnMenusFromCacheOrSource()
        {
            // Arrange
            var cancellationToken = CancellationToken.None;
            var expectedMenus = new List<MenuCacheResult>
    {
        new MenuCacheResult
        {
            MenuId = 1,
            Path = "/dashboard",
            Icon = "dashboard-icon",
            Order = 1,
            ParentId = null,
            ApplicationId = 1,
            Roles = new List<string> { "Admin" },
            LocalizationCode = "Dashboard",
            Localization = new List<LocalizationResult>
            {
                new LocalizationResult
                {
                    LocalizationLabelId = 10,
                    LanguageId = 1,
                    Text = "Dashboard"
                }
            },
            Children = new List<MenuCacheResult>()
        }
    };

            cacheServiceMock
                .Setup(c => c.GetOrCreateAsync<List<MenuCacheResult>>(AppConsts.CacheKeys.Menus, It.IsAny<Func<CancellationToken, ValueTask<List<MenuCacheResult>>>>(), null, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedMenus);

            cacheServiceMock
                .Setup(c => c.UpdateVersionAsync(AppConsts.CacheKeys.Menus, cancellationToken))
                .Returns(Task.FromResult(DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")));

            // Act
            var result = await menuService.GetAllMenusCacheAsync(cancellationToken);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedMenus);

            //cacheServiceMock.Verify(c => c.GetOrCreateAsync<List<MenuCacheResult>>(AppConsts.CacheKeys.Menus, It.IsAny<Func<CancellationToken, Task<List<MenuCacheResult>>>>()), Times.Once);
            //cacheServiceMock.Verify(c => c.UpdateVersionAsync(AppConsts.CacheKeys.Menus, cancellationToken), Times.Once);
        }

        [Fact]
        public async Task GetAllMenusAsync_ShouldReturnMenuList_WhenMenusExist()
        {
            // Arrange
            var menus = new List<Menu>
{
    new Menu
    {
        MenuId = 1,
        Path = "/dashboard",
        Order = 1,
        ParentMenuId = null,
        IsDeleted = false,
        MenuIcon = new MenuIcon { Value = "dashboard-icon" },
        LocalizationLabel = new LocalizationLabel
        {
            Code = "Dashboard",
            ApplicationId = 1,
            Localization = new List<Localization>
            {
                new Localization
                {
                    LocalizationLabelId = 10,
                    LanguageId = 1,
                    Text = "Dashboard"
                }
            }
        },
        AccessResource = new AccessResource
        {
            AccessRole = new List<AccessRole>
            {
                new AccessRole
                {
                    Role = new Microsoft.AspNetCore.Identity.IdentityRole<int>
                    {
                        Name = "Admin"
                    }
                }
            }
        }
    }
}.AsQueryable().BuildMock();


            repositoryMock.Setup(r => r.GetQuery<Menu>()).Returns(menus);

            // Act
            var result = await menuService.GetAllMenusAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("dashboard-icon", result[0].Icon);
            Assert.Equal("Dashboard", result[0].LocalizationCode);
            Assert.Contains("Admin", result[0].Roles);
        }

        [Fact]
        public void BuildMenuHierarchy_ReturnsCorrectHierarchy()
        {
            // Arrange
            var languageId = 1;
            var app = new ApplicationResult
            {
                Name = "CrossDesk 360",
                ApplicationId = 1,
                Identifier = "crossdesk360",
                BaseUrl = "http://base",
                Icon = "icon",
                Order = 1
            };

            var menus = new List<MenuCacheResult>
    {
        new MenuCacheResult
        {
            MenuId = 1,
            ParentId = null,
            Path = "/dashboard",
            Icon = "icon-dashboard",
            Order = 1,
            ApplicationId = 1,
            LocalizationCode = "menu.dashboard",
            Roles = new List<string> { "Admin" },
            Localization = new List<LocalizationResult>
            {
                new LocalizationResult { LanguageId = languageId, Text = "Dashboard" }
            }
        },
        new MenuCacheResult
        {
            MenuId = 2,
            ParentId = 1,
            Path = "/dashboard/reports",
            Icon = "icon-reports",
            Order = 2,
            ApplicationId = 1,
            LocalizationCode = "menu.reports",
            Roles = new List<string> { "Admin" },
            Localization = new List<LocalizationResult>
            {
                new LocalizationResult { LanguageId = languageId, Text = "Reports" }
            }
        }
    };

            // Act
            var result = menuService.BuildMenuHierarchy(menus, languageId, app);

            // Assert
            Assert.Single(result);
            var parent = result[0];
            Assert.Equal(1, parent.MenuId);
            Assert.Equal("Dashboard", parent.Text);
            Assert.Single(parent.Children);
            Assert.Equal(2, parent.Children[0].MenuId);
            Assert.Equal("Reports", parent.Children[0].Text);
        }

        [Fact]
        public async Task AddMenuAsync_ShouldAddMenuAndReturnMenuId()
        {
            // Arrange
            var command = new AddMenuCommand
            {
                AppId = 1,
                Path = "/dashboard",
                ParentId = null,
                MenuIconId = 10,
                LocalizationLabelId = 20
            };

            var menuId = 99;
            var accessResourceId = 77;
            var userId = 123;

            // Mock ResourceManager.Instance.UserId
            TestHttpContextHelper.SetUserId(userId);

            // Replace menuService with a mock to override GetNextOrder
            var menuServiceMock = new Mock<MenuService>(
                repositoryFactoryMock.Object,
                applicationServiceMock.Object,
                localizationServiceMock.Object,
                cacheServiceMock.Object
            )
            { CallBase = true };

            // Get repository from factory
            repositoryFactoryMock.Setup(x => x.CrossAccessRepository()).Returns(repositoryMock.Object);

            // Mock GetNextOrder
            menuServiceMock
                .Setup(s => s.GetNextOrder(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(5);

            // Mock AddAsync for AccessResource
            repositoryMock
                .Setup(r => r.AddAsync(It.IsAny<AccessResource>(), It.IsAny<bool>()))
                .Callback<AccessResource, bool>((a, _) => a.AccessResourceId = accessResourceId)
                .Returns(Task.CompletedTask);


            // Mock AddAsync for Menu
            repositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Menu>(), It.IsAny<bool>()))
                .Callback<Menu, bool>((m, _) => m.MenuId = menuId)
                .Returns(Task.CompletedTask);


            // Mock GetAllMenusAsync
            menuServiceMock
                .Setup(s => s.GetAllMenusAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<MenuCacheResult>());

            cacheServiceMock
                .Setup(x => x.SetAsync(It.IsAny<string>(), It.IsAny<object>(), null, null, It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            cacheServiceMock
                .Setup(x => x.UpdateVersionAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(DateTime.UtcNow.ToString("s"));

            // Act
            var result = await menuServiceMock.Object.AddMenuAsync(command);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(menuId, result);
        }

        [Fact]
        public async Task UpdateMenuAsync_ReturnsTrue_WhenMenuIsUpdatedSuccessfully()
        {
            // Arrange
            TestHttpContextHelper.SetUserId(123);
            var menuId = 1;
            var parentId = 10;

            var command = new UpdateMenuCommand
            {
                MenuId = menuId,
                Path = "/updated-path",
                ParentId = parentId,
                MenuIconId = 5,
                LocalizationLabelId = 6
            };

            var existingMenu = new Menu
            {
                MenuId = menuId,
                Path = "/original-path",
                IsDeleted = false
            };

            var parentMenu = new Menu
            {
                MenuId = parentId,
                IsDeleted = false
            };

            var menusQuery = new List<Menu> { existingMenu, parentMenu }
                .AsQueryable()
                .BuildMock();

            repositoryMock
                .Setup(r => r.GetQuery<Menu>())
                .Returns(menusQuery);

            repositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<Menu>(), true))
                .Returns(Task.CompletedTask);

            var menus = new List<MenuCacheResult>();

            var menuServiceMock = new Mock<MenuService>(
                repositoryFactoryMock.Object,
                applicationServiceMock.Object,
                localizationServiceMock.Object,
                cacheServiceMock.Object
            )
            { CallBase = true };

            menuServiceMock
                .Setup(m => m.GetAllMenusAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(menus);

            cacheServiceMock
                .Setup(c => c.SetAsync(AppConsts.CacheKeys.Menus, menus, null, null, It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            cacheServiceMock
                .Setup(c => c.UpdateVersionAsync(AppConsts.CacheKeys.Menus, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult("version"));

            // Act
            var result = await menuServiceMock.Object.UpdateMenuAsync(command);

            // Assert
            Assert.True(result);
            repositoryMock.Verify(r => r.UpdateAsync(It.Is<Menu>(m =>
                m.Path == command.Path &&
                m.ParentMenuId == command.ParentId &&
                m.MenuIconId == command.MenuIconId &&
                m.LocalizationLabelId == command.LocalizationLabelId
            ), true), Times.Once);
        }

        //[Fact]
        //public async Task DeleteMenuAsync_ReturnsTrue_WhenMenuIsDeletedSuccessfully()
        //{
        //    // Arrange
        //    var menuId = 1;
        //    var userId = 123;
        //    TestHttpContextHelper.SetUserId(userId);

        //    var command = new DeleteMenuCommand { MenuId = menuId };
        //    var existingMenu = new Menu { MenuId = menuId, IsDeleted = false };
        //    var menus = new List<MenuCacheResult>();


        //    var dbSetMock = new List<Menu> { existingMenu }.AsQueryable().BuildMockDbSet();
        //    repositoryMock.Setup(r => r.GetQuery<Menu>()).Returns(dbSetMock.Object);

        //    Menu? updatedMenu = null;

        //    repositoryMock
        //        .Setup(r => r.UpdateAsync(It.IsAny<Menu>(), true))
        //        .Callback<Menu, bool>((menu, _) => updatedMenu = menu)
        //        .Returns(Task.CompletedTask);

        //    var menuServiceMock = new Mock<MenuService>(
        //        repositoryFactoryMock.Object,
        //        applicationServiceMock.Object,
        //        localizationServiceMock.Object,
        //        cacheServiceMock.Object
        //    )
        //    { CallBase = true };

        //    menuServiceMock
        //        .Setup(m => m.GetAllMenusAsync(It.IsAny<CancellationToken>()))
        //        .ReturnsAsync(menus);

        //    cacheServiceMock
        //        .Setup(c => c.SetAsync(AppConsts.CacheKeys.Menus, menus, null, null, It.IsAny<CancellationToken>()))
        //        .Returns(ValueTask.CompletedTask);

        //    cacheServiceMock
        //        .Setup(c => c.UpdateVersionAsync(AppConsts.CacheKeys.Menus, It.IsAny<CancellationToken>()))
        //        .Returns(Task.FromResult("v1"));

        //    // Act
        //    var result = await menuServiceMock.Object.DeleteMenuAsync(command);

        //    // Assert
        //    Assert.True(result);
        //    Assert.NotNull(updatedMenu);
        //    Assert.True(updatedMenu.IsDeleted);
        //    Assert.Equal(userId, updatedMenu.ModifiedBy);
        //}

        [Fact]
        public async Task GetMenuByIdAsync_ShouldReturnCorrectMenu_WhenMenuExists()
        {
            // Arrange
            var menuId = 10;
            var query = new GetMenuByIdQuery { MenuId = menuId };
            var cancellationToken = CancellationToken.None;

            var menuList = new List<Menu>
    {
        new Menu
        {
            MenuId = 10,
            Path = "dashboard",
            MenuIconId = 2,
            Order = 1,
            ParentMenuId = null,
            IsDeleted = false,
            LocalizationLabel = new LocalizationLabel
            {
                ApplicationId = 1,
                LocalizationLabelId = 100
            }
        }
    };

            var mockQuery = menuList.AsQueryable().BuildMock();
            repositoryMock.Setup(r => r.GetQuery<Menu>()).Returns(mockQuery);

            // Act
            var result = await menuService.GetMenuByIdAsync(query, cancellationToken);

            // Assert
            result.Should().NotBeNull();
            result.MenuId.Should().Be(10);
            result.Path.Should().Be("dashboard");
            result.Order.Should().Be(1);
            result.IconId.Should().Be(2);
            result.ApplicationId.Should().Be(1);
            result.LocalizationLabelId.Should().Be(100);
        }

        [Fact]
        public async Task GetMenuIconsAsync_ShouldReturnListOfMenuIcons()
        {
            // Arrange
            var menuIcons = new List<MenuIcon>
            {
                new MenuIcon { MenuIconId = 1, Name = "Dashboard", Value = "dashboard-icon" },
                new MenuIcon { MenuIconId = 2, Name = "Settings", Value = "settings-icon" }
            };

            var queryable = menuIcons.AsQueryable().BuildMock(); // Using MockQueryable.Moq
            repositoryMock.Setup(x => x.GetQuery<MenuIcon>()).Returns(queryable);

            // Act
            var result = await menuService.GetMenuIconsAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<List<GetMenuIconsResult>>();
            result.Should().HaveCount(2);
            result[0].Name.Should().Be("Dashboard");
            result[1].Value.Should().Be("settings-icon");
        }

    //    [Fact]
    //    public async Task GetNextOrder_ShouldReturnNextOrder_WhenParentMenuIdIsNotNull()
    //    {
    //        // Arrange
    //        int parentMenuId = 5;
    //        int appId = 1;
    //        var cancellationToken = CancellationToken.None;

    //        var mockMenuList = new List<Menu>
    //{
    //    new Menu { MenuId = 1, ParentMenuId = 5, Order = 3, IsDeleted = false },
    //    new Menu { MenuId = 2, ParentMenuId = 5, Order = 5, IsDeleted = false },
    //    new Menu { MenuId = 3, ParentMenuId = 6, Order = 2, IsDeleted = false }, // different parent
    //    new Menu { MenuId = 4, ParentMenuId = 5, Order = 1, IsDeleted = true },  // deleted
    //};

    //        var queryable = mockMenuList.AsQueryable().BuildMock();
    //        repositoryMock.Setup(r => r.GetQuery<Menu>()).Returns(queryable);

    //        // Use reflection to invoke private method
    //        var method = typeof(MenuService).GetMethod("GetNextOrder", BindingFlags.NonPublic | BindingFlags.Instance);

    //        var resultTask = (Task<int>)method.Invoke(menuService, new object[] { parentMenuId, appId, cancellationToken });
    //        var result = await resultTask;

    //        // Assert
    //        result.Should().Be(6); // Max order is 5, so next should be 6
    //    }
    //    [Fact]
    //    public async Task GetNextOrder_ShouldReturnNextOrder_WhenParentMenuIdIsNull()
    //    {
    //        // Arrange
    //        int? parentMenuId = null;
    //        int appId = 1;
    //        var cancellationToken = CancellationToken.None;

    //        var mockMenuList = new List<Menu>
    //{
    //    new Menu
    //    {
    //        MenuId = 1,
    //        ParentMenuId = null,
    //        Order = 2,
    //        IsDeleted = false,
    //        LocalizationLabel = new LocalizationLabel { ApplicationId = 1 }
    //    },
    //    new Menu
    //    {
    //        MenuId = 2,
    //        ParentMenuId = null,
    //        Order = 4,
    //        IsDeleted = false,
    //        LocalizationLabel = new LocalizationLabel { ApplicationId = 1 }
    //    },
    //    new Menu
    //    {
    //        MenuId = 3,
    //        ParentMenuId = null,
    //        Order = 1,
    //        IsDeleted = true,
    //        LocalizationLabel = new LocalizationLabel { ApplicationId = 1 }
    //    },
    //    new Menu
    //    {
    //        MenuId = 4,
    //        ParentMenuId = null,
    //        Order = 5,
    //        IsDeleted = false,
    //        LocalizationLabel = new LocalizationLabel { ApplicationId = 2 } // different app
    //    }
    //};

    //        var queryable = mockMenuList.AsQueryable().BuildMock();
    //        repositoryMock.Setup(r => r.GetQuery<Menu>()).Returns(queryable);

    //        // Use reflection to invoke private method
    //        var method = typeof(MenuService).GetMethod("GetNextOrder", BindingFlags.NonPublic | BindingFlags.Instance);

    //        var resultTask = (Task<int>)method.Invoke(menuService, new object[] { parentMenuId, appId, cancellationToken });
    //        var result = await resultTask;

    //        // Assert
    //        result.Should().Be(5); // Max order for appId=1 is 4, so next is 5
    //    }

    }
}

