using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Menus.Get
{
    public class GetMenusQuery : IRequest<Result>
    {
        public bool showAll { get; set;}
    }
}
