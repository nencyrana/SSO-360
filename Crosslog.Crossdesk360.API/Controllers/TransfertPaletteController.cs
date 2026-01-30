using Crosslog.Crossdesk360.Application.Features.TransfertPallete.MasterPackIdCibleTextChanged;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/transfert-pallete")]
    [ApiController]
    [Authorize]
    public class TransfertPaletteController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("masterpack-id-cible-text-changed")]
        public async Task<IActionResult> MasterPackIdCibleTextChanged([FromBody] MasterPackIdCibleTextChangedCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }

    }
}
