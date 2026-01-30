using Crosslog.Crossdesk360.Application.Features.Accueil.GetDashboard;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/accueil")]
    [ApiController]
    [Authorize]
    public class AccueilController(IMediator mediator) : ApiControllerBase
    {
        [HttpGet("get-dashboard")]
        public async Task<IActionResult> GetDashboard([FromQuery] GetDashboardQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }


    }
}
