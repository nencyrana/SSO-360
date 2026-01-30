using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Menus.Delete
{
    public class DeleteMenuCommand : IRequest<Result>
    {
        public int MenuId { get; set; }
    }
}
