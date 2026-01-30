using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Menus.Add
{
    public class AddMenuCommand : IRequest<Result>
    {
        public int? ParentId { get; set; }
        public int AppId { get; set; }
        public string Path { get; set; }
        public int MenuIconId { get; set; }
        public int LocalizationLabelId { get; set; }
        public bool IsOnProduction { get; set; }
    }
}
