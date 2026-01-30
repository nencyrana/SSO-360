using Crosslog.Crossdesk360.Application.Features.Declaration.DownloadTruckCSV;
using Crosslog.Crossdesk360.Application.Features.Declaration.TruckTextChanged;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/declaration")]
    [ApiController]
    [Authorize]
    public class DeclarationController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("truck-text-changed")]
        public async Task<IActionResult> TruckTextChanged([FromBody] TruckTextChangedCommand cmd,
               CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(cmd, cancellationToken));
        }

        [HttpGet("download-truck-csv")]
        public async Task<IActionResult> DownloadTruckCSV(
            [FromQuery] DownloadTruckCSVQuery query,
            CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query, cancellationToken));
        }
    }
}
