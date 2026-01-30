using Crosslog.Crossdesk360.Application.Features.CacheManagement.DeleteCache;
using Crosslog.Crossdesk360.Application.Features.CacheManagement.GetCacheExpiry;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.RefreshCache;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/cache-info")]
    [ApiController]
    public class CacheManagementController(IMediator mediator) : ApiControllerBase
    {
        [Authorize]
        [HttpGet("get-cache-expire-info/{keys}")]
        public async Task<IActionResult> GetCacheExpireInfo(string keys)
        {
            return ApiResult(await mediator.Send(new GetCacheExpiryQuery() { Keys = keys}));
        }

        [Authorize]
        [HttpDelete("delete-cache/{key}")]
        public async Task<IActionResult> DeleteCache(string key)
        {
            return ApiResult(await mediator.Send(new DeleteCacheCommand() { Key = key }));
        }

        [HttpPost("refresh-cache")]
        public async Task<IActionResult> RefreshCache([FromBody] RefreshCacheCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
    }
}
