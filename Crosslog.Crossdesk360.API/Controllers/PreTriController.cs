using Crosslog.Crossdesk360.Application.Features.PreTri.CloseSorting;
using Crosslog.Crossdesk360.Application.Features.PreTri.ProductCodeChange;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/pre-tri")]
    [Authorize]
    [ApiController]
    public class PreTriController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("product-code-change")]
        public async Task<IActionResult> ProductCodeChange([FromBody] PreTriProductCodeChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("close-sorting")]
        public async Task<IActionResult> CloseSorting([FromQuery] CloseSortingQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
    }
}
