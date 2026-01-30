using Crosslog.Crossdesk360.Application.Features.CrossDocking.GenerateCrossdocking;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/crossdocking")]
    [ApiController]
    [Authorize]
    public class CrossDockingController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("generate-crossdocking")]
        public async Task<IActionResult> GenerateCrossdocking([FromBody] GenerateCrossdockingCommand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);
            return ApiResult(result);
        }
    }
}
