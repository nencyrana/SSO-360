using Crosslog.Crossdesk360.Application.Features.TriColis.ColisTextChanged;
using Crosslog.Crossdesk360.Application.Features.TriColis.NewButtonClick;
using Crosslog.Crossdesk360.Application.Features.TriColis.PaletteTextChanged;
using Crosslog.Crossdesk360.Application.Features.TriColis.UpdateMasterAirWayBillState;
using Crosslog.Crossdesk360.Application.Features.TriColis.ValidateTriClick;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/tricolis")]
    [Authorize]
    [ApiController]
    public class TriColisController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("colis-text-changed")]
        public async Task<IActionResult> ColisTextChanged([FromBody] ColisTextChangedCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }

        [HttpPost("update-master-airwaybill-state")]
        public async Task<IActionResult> UpdateMasterAirWayBillState([FromBody] UpdateMasterAirWayBillStateCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }
        [HttpPost("create-new-masterpack-button-click")]
        public async Task<IActionResult> CreateNewMasterPackButtonClick([FromBody] CreateNewMasterPackButtonClickCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }

        [HttpPost("validate-tri-click")]
        public async Task<IActionResult> ValidateTriClick([FromBody] ValidateTriClickCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }

        [HttpPost("palette-text-changed")]
        public async Task<IActionResult> PaletteTextChanged([FromBody] PaletteTextChangedCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }
    }
}
