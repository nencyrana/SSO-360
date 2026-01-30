using Crosslog.Crossdesk360.Application.Features.SupplierOrder.CancelSupplierOrder;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.CloseSupplierOrder;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.CreatedSupplierOrder;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplieOrderStorage;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderDetail;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderLines;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderMovements;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrders;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.SupplierOrderState;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.UpdateSupplierOrder;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Authorize]
    [Route("api/supplier-order")]
    [ApiController]
    public class SupplierOrderController(IMediator mediator) : ApiControllerBase
    {
        [Authorize]
        [HttpPost("get-supplier-orders")]
        public async Task<IActionResult> GetSupplierOrders([FromBody] GetSupplierOrdersQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-supplier-order-detail")]
        public async Task<IActionResult> GetSupplierOrder([FromQuery] SupplierOrderDetailQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-supplier-order-lines")]
        public async Task<IActionResult> GetSupplierOrderLines([FromQuery] GetSupplierOrderLinesQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-supplier-order-movements")]
        public async Task<IActionResult> GetSupplierOrderMovements([FromQuery] GetSupplierOrderMovementsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-supplier-order-storage")]
        public async Task<IActionResult> GetSupplierOrderStorage([FromQuery] GetSupplierOrderStorageQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpPost("close-supplier-order")]
        public async Task<IActionResult> CloseSupplierOrder([FromBody] CloseSupplierOrderQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpPost("cancel-supplier-order")]
        public async Task<IActionResult> CancelSupplierOrder([FromQuery] CancelSupplierOrderQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpPost("create-supplier-order")]
        public async Task<IActionResult> CreateSupplierOrder([FromBody] CreateSupplierOrderCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpPost("update-supplier-order")]
        public async Task<IActionResult> UpdateSupplierOrder([FromBody] UpdateSupplierOrderCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpGet("get-supplier-order-states")]
        public async Task<IActionResult> GetSupplierOrderStates([FromQuery] SupplierOrderStatesQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
    }
}
