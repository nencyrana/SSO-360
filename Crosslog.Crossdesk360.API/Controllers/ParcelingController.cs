using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Application.Features.Parcel.Get;
using Crosslog.Crossdesk360.Application.Features.Parcel.GetPack;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Authorize]
    [Route("api/parceling")]
    [ApiController]
    public class ParcelingController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("get-parceling-order-informations")]
        public async Task<IActionResult> GetParcelingOrderInformation([FromBody] GetParcelingOrderInformationQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("finish-parceling")]
        public async Task<IActionResult> FinishParceling([FromBody] FinishParcelingCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-pack-details/{id}")]
        public async Task<IActionResult> GetPackDetails(int id)
        {
            return ApiResult(await mediator.Send(new GetPackDetailsQuery { CustomerId = id }));
        }

    }

}
