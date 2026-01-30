using Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationBac.BacTextChange;
using Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationBac.RafaleTextChange;
using Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationMeuble.RafaleTextChange;
using Crosslog.Crossdesk360.Application.Features.TriRamasse.Meuble.GetMeubleList;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/tri-ramasse")]
    [Authorize]
    [ApiController]
    public class TriRamasseController(IMediator mediator) : ApiControllerBase
    {
        //Affectation Meuble Tab
        [HttpPost("affectation-meuble-rafale-text-change")]
        public async Task<IActionResult> RafaleTextChangeMeubleTab([FromBody] RafaleTextChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        //Affectation Bac Tab
        [HttpPost("affectation-bac-rafale-text-change")]
        public async Task<IActionResult> RafaleTextChangeBacTab([FromBody] RafaleTextChangeQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("affectation-bac-text-change")]
        public async Task<IActionResult> BacTextChangeBacTab([FromBody] BacTextChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        //Meuble Tab
        [HttpPost("get-meuble-list")]
        public async Task<IActionResult> GetMeubleList([FromBody] GetMeubleListQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
    }
}
