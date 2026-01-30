using Crosslog.Crossdesk360.Application.Features.ControleColis.AffectTemporaryPack;
using Crosslog.Crossdesk360.Application.Features.ControleColis.GetControlPack;
using Crosslog.Crossdesk360.Application.Features.ControleColis.GetProductCode;
using Crosslog.Crossdesk360.Application.Features.ControleColis.UpdateControlPack;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Authorize]
    [Route("api/controle-colis")]
    [ApiController]
    public class ControleColisController(IMediator mediator) : ApiControllerBase
    {
        [HttpGet("get-control-pack")]
        public async Task<IActionResult> GetControlPack([FromQuery] GetControlPackQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("update-control-pack")]
        public async Task<IActionResult> UpdateControlPack([FromBody] UpdateControlPackCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("affect-temporary-pack")]
        public async Task<IActionResult> AffectTemporaryPack([FromBody] AffectTemporaryPackCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-product-code")]
        public async Task<IActionResult> GetProductCode([FromQuery] GetProductCodeQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
    }
}
