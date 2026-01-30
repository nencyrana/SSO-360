using Crosslog.Crossdesk360.Application.Features.OrderManagement.CancelOrderOnBlockingInstruction;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.CancelPartialOrder;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.DeleteOrderInstructionDocument;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.DeletePackInstructionDocument;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.DeletePalletInstructionDocument;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetDocumentsByType;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrderLinesPartial;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForInstructionDocumentaire;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForPartialExpedition;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersStatesForInstructionsDocuments;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetPackById;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GroupingOrders;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.IsCarrierManagedByCustomer;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetAuthorizationNumberPallet;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderAuthorizationNumber;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderToSendAsPartial;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderUploadPackDocumentType;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderUploadPalletDocumentType;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UngroupOrder;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UnlockBlockingOrderDocumentInstruction;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UpdatePickupRequest;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadDocumentOrder;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadDocumentOrderPack;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadPackFile;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.ValidatePalletization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Authorize]
    [Route("api/order-management")]
    [ApiController]
    public class OrderManagementController(IMediator mediator) : ApiControllerBase
    {
        [HttpGet("get-orders-for-partial-expedition")]
        public async Task<IActionResult> GetOrdersForPartialExpedition([FromQuery] GetOrdersForPartialExpeditionQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-order-lines-partial")]
        public async Task<IActionResult> GetOrderLinesPartial([FromQuery] GetOrderLinesPartialQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("set-order-to-send-as-partial")]
        public async Task<IActionResult> SetOrderToSendAsPartial([FromBody] SetOrderToSendAsPartialCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("cancel-partial-order")]
        public async Task<IActionResult> CancelPartialOrder([FromBody] CancelPartialOrderCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-order-states-for-instruction-documentaire")]
        public async Task<IActionResult> GetOrdersStatesForInstructionDocumentaire()
        {
            return ApiResult(await mediator.Send(new GetOrdersStatesForInstructionDocumentaireQuery { }));
        }
        [HttpGet("get-orders-for-instruction-documentaire")]
        public async Task<IActionResult> GetOrdersForInstructionDocumentaire([FromQuery] GetOrdersForInstructionDocumentaireQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("unlock-blocking-order-document-instruction")]
        public async Task<IActionResult> UnlockBlockingOrderDocumentInstruction([FromBody] UnlockBlockingOrderDocumentInstructionCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("upload-document-order")]
        public async Task<IActionResult> UploadDocumentOrder([FromForm] UploadDocumentOrderCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-documents-by-type")]
        public async Task<IActionResult> GetDocumentsByType([FromQuery] GetDocumentsByTypeQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("set-order-authorization-number")]
        public async Task<IActionResult> SetOrderAuthorizationNumber([FromBody] SetOrderAuthorizationNumberCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpDelete("delete-order-instruction-document")]
        public async Task<IActionResult> DeleteOrderInstructionDocument([FromQuery] DeleteOrderInstructionDocumentCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("grouping-orders")]
        public async Task<IActionResult> GroupingOrders([FromBody] GroupingOrdersCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("cancel-order-on-blocking-instruction")]
        public async Task<IActionResult> CancelOrderOnBlockingInstruction([FromBody] CancelOrderOnBlockingInstructionCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("ungroup-order")]
        public async Task<IActionResult> UnGroupOrder([FromBody] UngroupOrderCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("validate-palletization")]
        public async Task<IActionResult> ValidatePalletization([FromBody] ValidatePalletizationCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("set-order-upload-pack-document-type")]
        public async Task<IActionResult> SetOrderUploadPackDocumentType([FromBody] SetOrderUploadPackDocumentTypeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("upload-pack-file")]
        public async Task<IActionResult> UploadPackFile([FromForm] UploadPackFileCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("update-pickup-request")]
        public async Task<IActionResult> UpdatePickupRequest([FromBody] UpdatePickupRequestCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("set-authorization-number-pallet")]
        public async Task<IActionResult> SetAuthorizationNumberPallet([FromBody] SetAuthorizationNumberPalletCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("set-order-upload-pallet-document-type")]
        public async Task<IActionResult> SetOrderUploadPalletDocumentType([FromBody] SetOrderUploadPalletDocumentTypeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpDelete("delete-order-instruction-document-for-group")]
        public async Task<IActionResult> DeleteOrderInstructionDocumentForGroup([FromQuery] DeleteOrderInstructionDocumentForGroupCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpDelete("delete-pallet-instruction-document")]
        public async Task<IActionResult> DeletePalletInstructionDocument([FromQuery] DeletePalletInstructionDocumentCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-pack-by-id")]
        public async Task<IActionResult> GetPackById([FromQuery] GetPackByIdQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("upload-document-order-pack")]
        public async Task<IActionResult> UploadDocumentOrderPack([FromForm] UploadDocumentOrderPackCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("is-carrier-service-managed-by-customer")]

        public async Task<IActionResult> IsCarrierServiceManagedByCustomer([FromQuery] IsCarrierServiceManagedByCustomerQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
    }
}
