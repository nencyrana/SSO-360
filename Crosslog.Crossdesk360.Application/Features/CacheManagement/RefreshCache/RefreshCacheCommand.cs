using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.RefreshCache
{
    public class RefreshCacheCommand : IRequest<Result>
    {
        public string Key { get; set; }
    }
}
