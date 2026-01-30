using Crosslog.Crossdesk360.Application.Features.Chargement.CarrierIndexChanged;
using Crosslog.Crossdesk360.Application.Features.Chargement.CreateNewTruckButtonClick;
using Crosslog.Crossdesk360.Application.Features.Chargement.IdentifiantTextChanged;
using Crosslog.Crossdesk360.Application.Features.Chargement.WarehouseIndexChanged;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/chargement")]
    [Authorize]
    [ApiController] 
    public class ChargementController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("create-new-truck")]
        public async Task<IActionResult> CreateNewTruck([FromBody] CreateNewTruckButtonClickCommand cmd, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(cmd, cancellationToken));
        }

        [HttpPost("identifiant-text-changed")]
        public async Task<IActionResult> IdentifiantTextChanged([FromBody] IdentifiantTextChangedCommand cmd, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(cmd, cancellationToken));
        }

        [HttpGet("warehouse-index-changed")]
        public async Task<IActionResult> WarehouseIndexChanged([FromQuery] WarehouseIndexChangedQuery query, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query, cancellationToken));
        }

        [HttpPost("carrier-index-changed")]
        public async Task<IActionResult> CarrierIndexChanged([FromBody] CarrierIndexChangedCommand cmd, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(cmd, cancellationToken));
        }
    }
}
