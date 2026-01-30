using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.CacheManagement.DeleteCache
{
    public class DeleteCacheCommand : IRequest<Result>
    {
        public string Key { get; set; }
    }
}
