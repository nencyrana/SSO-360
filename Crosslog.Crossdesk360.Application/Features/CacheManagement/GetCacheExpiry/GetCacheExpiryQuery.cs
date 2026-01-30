using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.CacheManagement.GetCacheExpiry
{
    public class GetCacheExpiryQuery : IRequest<Result>
    {
        public string Keys { get; set; }
    }
}
