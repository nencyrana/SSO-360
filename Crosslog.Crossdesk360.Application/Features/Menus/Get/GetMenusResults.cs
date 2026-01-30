using Crosslog.Crossdesk360.Application.Features.Localization.Get;
using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Application.Features.Menus.Get
{
    public class ApplicationResult
    {
        public int ApplicationId { get; set; }
        public string Name { get; set; }
        public string Identifier { get; set; }
        public string Icon { get; set; }
        public int Order { get; set; }
        public string Position { get; set; }
        public string BaseUrl { get; set; }
    }

    public class MenuResult
    {
        public int MenuId { get; set; }
        public int? ParentId { get; set; }
        public string Text { get; set; }
        public int AppId { get; set; }
        public string AppName { get; set; }
        public string AppIdentifier { get; set; }
        public string BaseUrl { get; set; }
        public string Path { get; set; }
        public string Icon { get; set; }
        public int Order { get; set; }
        public List<MenuResult> Children { get; set; }
        public string LocalizationCode { get; set; }
        public bool IsOnProduction { get; set; }
    }

    public class MenuCacheResult
    {
        public int MenuId { get; set; }
        public string Path { get; set; }
        public string Icon { get; set; }
        public int Order { get; set; }
        public int? ParentId { get; set; }
        public int ApplicationId { get; set; }
        public string LocalizationCode { get; set; }
        public List<MenuCacheResult> Children { get; set; }
        public List<LocalizationResult> Localization { get; set; }
        public List<string> Roles { get; set; }
        public bool IsOnProduction { get; set; }
    }

}
