using Crosslog.Crossdesk360.Application.Features.EasyColis;
using Crosslog.Crossdesk360.Application.Features.EasyColis.CheckCollectRequest;
using Crosslog.Crossdesk360.Application.Features.EasyColis.DeleteCollect;
using Crosslog.Crossdesk360.Application.Features.EasyColis.ExportTracking;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetCollectes;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetCommunication;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetLastestPackForCustomer;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetTrucksForCustomer;
using Crosslog.Crossdesk360.Application.Features.EasyColis.PrintTruckDocuments;
using Crosslog.Crossdesk360.Application.Features.EasyColis.UpdateBagCount;
using Crosslog.Crossdesk360.Application.Features.EasyColis.ValidatePickupRequest;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/easycolis")]
    [ApiController]
    public class EasyColisController(IMediator mediator) : ApiControllerBase
    {
        [HttpGet("get-latest-pack-for-customer")]
        public async Task<IActionResult> GetLatestPackForCustomer()
        {
            return ApiResult(await mediator.Send(new GetLatestPackForCustomerQuery { }));
        }

        [HttpGet("get-communication")]
        public async Task<IActionResult> GetCommunication()
        {
            return ApiResult(await mediator.Send(new GetCommunicationQuery { }));
        }

        [HttpGet("get-trucks-for-customer")]
        public async Task<IActionResult> GetTrucksForCustomerQuery([FromQuery] GetTrucksForCustomerQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("export-tracking")]
        public async Task<IActionResult> ExportTracking([FromQuery] ExportTrackingQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("print-truck-documents")]
        public async Task<IActionResult> PrintTruckDocuments([FromQuery] PrintTruckDocumentsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-collectes")]
        public async Task<IActionResult> GetCollectes()
        {
            return ApiResult(await mediator.Send(new GetCollectesQuery { }));
        }

        [HttpPost("check-collect-request")]
        public async Task<IActionResult> CheckCollectRequest([FromBody] CheckCollectRequestQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpPost("validate-pickup-request")]
        public async Task<IActionResult> ValidatePickupRequest([FromBody] ValidatePickupRequestCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpPost("update-bag-count")]
        public async Task<IActionResult> UpdateBagCount([FromBody] UpdateBagCountCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpPost("delete-collect")]
        public async Task<IActionResult> DeleteCollect([FromBody] DeleteCollectCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

    }
}
