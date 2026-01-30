using Crosslog.Crossdesk360.Application.Features.MonoProduct.AffectationZone.ZoneChange;
using Crosslog.Crossdesk360.Application.Features.MonoProduct.AffectationZone.ZoneProductCodeChange;
using Crosslog.Crossdesk360.Application.Features.MonoProduct.Conditionnement.ConditionnementProductCodeChange;
using Crosslog.Crossdesk360.Application.Features.MonoProduct.Conditionnement.Validate;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/mono-product")]
    [Authorize]
    [ApiController]
    public class MonoProductController(IMediator mediator) : ApiControllerBase
    {
        //Affectation-Zone
        [HttpPost("affectation-zone-product-text-change")]
        public async Task<IActionResult> ProductTextChange([FromBody] ZoneProductCodeChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("affectation-zone-text-change")]
        public async Task<IActionResult> ZoneTextChange([FromBody] ZoneTextChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        //Conditionnement
        [HttpPost("conditionnement-product-text-change")]
        public async Task<IActionResult> ConditionnementProductTextChange([FromBody] ConditionnementProductCodeChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("validate-conditionnement")]
        public async Task<IActionResult> Validate([FromBody] ValidateCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
    }
}
