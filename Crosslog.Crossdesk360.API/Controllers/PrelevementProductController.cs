using Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.GetPrelevementModeleList;
using Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.LocationChange;
using Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.ValidatePrelevementModele;
using Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.CloseBurst;
using Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.RafaleTextChange;
using Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.RowClicked;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/prelevement-product")]
    [ApiController]
    [Authorize]
    public class PrelevementProductController(IMediator mediator) : ApiControllerBase
    {
        [HttpGet("rafale-text-change")]
        public async Task<IActionResult> RafaleTextChange([FromQuery] ListeModeleRafaleChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("close-burst-model")]
        public async Task<IActionResult> CloseBurstModel([FromBody] ListeModeleCloseBurstCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("update-burst-model")]
        public async Task<IActionResult> UpdateBurstModelLogin([FromBody] UpdateBurstModelCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-prelevement-modele")]
        public async Task<IActionResult> GetPrelevementModeleList([FromQuery] GetPrelevementModeleListQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("validate-prelevement-modele")]
        public async Task<IActionResult> ValidatePrelevementModele([FromBody] ValidatePrelevementModeleCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("location-change")]
        public async Task<IActionResult> LocationChange([FromBody] LocationChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
    }
}
