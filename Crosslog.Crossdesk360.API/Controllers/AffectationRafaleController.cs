using Crosslog.Crossdesk360.Application.Features.AffectationRafale;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/affectation-rafale")]
    [Authorize]
    [ApiController]
    public class AffectationRafaleController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("update-burst-box")]
        public async Task<IActionResult> AllocateBurstToBox([FromBody] UpdateBurstBoxCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
    }
}
