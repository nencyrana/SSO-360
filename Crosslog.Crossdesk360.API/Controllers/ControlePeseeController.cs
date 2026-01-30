using Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxNumberChange;
using Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxWeightChange;
using Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleValidateClick;
using Crosslog.Crossdesk360.Application.Features.ControlePesee.ProduitAnomalie;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Authorize]
    [Route("api/controle-pesee")]
    [ApiController]
    public class ControlePeseeController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("produit-anomalie")]
        public async Task<IActionResult> ProduitAnomalie([FromBody] ProduitAnomalieCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("handle-box-number-change")]
        public async Task<IActionResult> HandleBoxNumberChange([FromBody] HandleBoxNumberChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("handle-validate-click")]
        public async Task<IActionResult> HandleValidateClick([FromBody] HandleValidateClickCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("handle-box-weight-change")]
        public async Task<IActionResult> HandleBoxWeightChange([FromBody] HandleBoxWeightChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
    }
}
