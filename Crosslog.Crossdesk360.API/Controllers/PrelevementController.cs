using Crosslog.Crossdesk360.Application.Features.Prelevment.CloseBurst;
using Crosslog.Crossdesk360.Application.Features.Prelevment.GetPrelevementList;
using Crosslog.Crossdesk360.Application.Features.Prelevment.ProductCodeChange;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Authorize]
    [Route("api/ramasse-prelevement")]
    [ApiController]
    public class PrelevementController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("get-prelevement-list")]
        public async Task<IActionResult> PageLoad([FromBody] GetPrelevementListQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpPost("product-code-change")]
        public async Task<IActionResult> ProductCodeChange([FromBody] ProductCodeChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpPost("close-burst")]
        public async Task<IActionResult> CloseBurst([FromQuery] CloseBurstCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
    }
}
