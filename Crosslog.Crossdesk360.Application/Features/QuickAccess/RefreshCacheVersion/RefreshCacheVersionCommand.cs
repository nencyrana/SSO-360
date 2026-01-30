using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.RefreshCacheVersion
{
    public class RefreshCacheVersionCommand : IRequest<Result>
    {
        public string? Key { get; set; }
    }
}
