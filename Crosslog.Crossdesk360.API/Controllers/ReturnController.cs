using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.CreateEnsemble;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetOrderReturnsForCustomer;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.DecreaseQuantity;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GenerateCustomerReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetCustomerOrder;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetOrderReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetOrderReturnMotive;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetOrderReturnQuality;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.UpdateOrderReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ValidateOrderReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ValidateRetour;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetRetourMotifs;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.DeleteRetour;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.CreateCustomerReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.UpdateCustomerReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ReopenCustomerReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.DownloadInvoiceReturn;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/return")]
    [ApiController]
        public class ReturnController(IMediator mediator) : ApiControllerBase
        {
        //[RequireCustomerId]
        [HttpGet("get-order-return")]
        public async Task<IActionResult> GetOrderReturn([FromQuery] GetOrderReturnQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        //[RequireCustomerId]
        [HttpPost("get-customer-orders")]
        public async Task<IActionResult> GetCustomerOrders([FromBody] GetCustomerOrderQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [RequireCustomerId]
        [HttpGet("get-order-return-motive")]
        public async Task<IActionResult> GetOrderReturnMotive()
        {
            return ApiResult(await mediator.Send(new GetOrderReturnMotiveQuery { }));
        } 
        
        [RequireCustomerId]
        [HttpGet("get-order-return-quality")]
        public async Task<IActionResult> GetOrderReturnQuality()
        {
            return ApiResult(await mediator.Send(new GetOrderReturnQualityQuery { }));
        }
        //[RequireCustomerId]
        [HttpPost("update-order-return")]
        public async Task<IActionResult> UpdateOrderReturn([FromBody] UpdateOrderReturnCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        //[RequireCustomerId]
        [HttpPost("generate-customer-return")]
        public async Task<IActionResult> GenerateCustomerReturn([FromBody] GenerateCustomerReturnCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        //[RequireCustomerId]
        [HttpPost("validate-order-return")]
        public async Task<IActionResult> ValidateOrderReturn([FromBody] ValidateOrderReturnCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("decrease-quantity")]
        public async Task<IActionResult> DecreaseQuantity([FromBody] DecreaseQuantityCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("create-ensemble")]
        public async Task<IActionResult> CreateEnsemble([FromBody] CreateEnsembleCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("validate-retour")]
        public async Task<IActionResult> ValidateRetour([FromBody] ValidateRetourCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-order-returns-for-customer")]
        public async Task<IActionResult> GetOrderReturnsForCustomer([FromQuery] GetOrderReturnsForCustomerQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-retour-motifs")]
        public async Task<IActionResult> GetRetourMotifs([FromQuery] GetRetourMotifQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpDelete("delete-retour")]
        public async Task<IActionResult> DeleteRetour([FromQuery] DeleteRetourCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("create-customer-return")]
        public async Task<IActionResult> CreateCustomerReturn([FromBody] CreateCustomerReturnCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }
        [HttpPost("update-customer-return")]
        public async Task<IActionResult> UpdateCustomerReturn([FromBody] UpdateCustomerReturnCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }
        [HttpPost("reopen-customer-return")]
        public async Task<IActionResult> ReopenCustomerReturn([FromBody] ReopenCustomerReturnCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }
        [HttpGet("download-invoice-return")]
        public async Task<IActionResult> DownloadInvoiceReturn([FromQuery] DownloadInvoiceReturnQuery query, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query, cancellationToken));
        }
    }
}
