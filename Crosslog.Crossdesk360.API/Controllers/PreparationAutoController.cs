using Crosslog.Crossdesk360.Application.Features.PreparationAuto.Preparer;
using Crosslog.Crossdesk360.Application.Features.PreparationAuto.Reprint;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/preparation-auto")]
    [Authorize]
    [ApiController]
    public class PreparationAutoController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("preparer")]
        public async Task<IActionResult> PreparebtnClick(PreparerCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("reprint")]
        public async Task<IActionResult> PrintbtnClick(ReprintCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
    }
}
