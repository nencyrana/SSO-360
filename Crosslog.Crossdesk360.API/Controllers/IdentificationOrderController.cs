using Crosslog.Crossdesk360.Application.Features.IdentificationOrder.CloseArrival;
using Crosslog.Crossdesk360.Application.Features.IdentificationOrder.CloseIdentificationOrder;
using Crosslog.Crossdesk360.Application.Features.IdentificationOrder.GetIdentificationOrders;
using Crosslog.Crossdesk360.Application.Features.IdentificationOrder.GetSupplierOrderRetail;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/identification-order")]
    [Authorize]
    [ApiController]
    public class IdentificationOrderController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("get-identification-orders")]
        public async Task<IActionResult> GetIdentificationOrders([FromBody] IdentificationOrderQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("close-arrival")]
        public async Task<IActionResult> CloseArrival([FromQuery] CloseArrivalCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("get-supplier-order-retail")]
        public async Task<IActionResult> GetSupplierOrderRetail([FromBody] GetSupplierOrderRetailQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("close-identification-order")]
        public async Task<IActionResult> CloseIdentificationOrder([FromBody] CloseIdentificationOrderQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
    }
}
