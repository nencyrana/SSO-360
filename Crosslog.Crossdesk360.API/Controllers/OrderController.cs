using Crosslog.Crossdesk360.Application.Features.Order.AddComment;
using Crosslog.Crossdesk360.Application.Features.Order.AddOrderLine;
using Crosslog.Crossdesk360.Application.Features.Order.AddSerial;
using Crosslog.Crossdesk360.Application.Features.Order.AnonymizeCustomerOrder;
using Crosslog.Crossdesk360.Application.Features.Order.CancelOrder;
using Crosslog.Crossdesk360.Application.Features.Order.CancelPack;
using Crosslog.Crossdesk360.Application.Features.Order.CancelPacks;
using Crosslog.Crossdesk360.Application.Features.Order.CreateLitige;
using Crosslog.Crossdesk360.Application.Features.Order.CreateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.DeleteSerial;
using Crosslog.Crossdesk360.Application.Features.Order.GeneratePackWeightProof;
using Crosslog.Crossdesk360.Application.Features.Order.GenerateReturnLabel;
using Crosslog.Crossdesk360.Application.Features.Order.GetAvailableProductLots;
using Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetCarrierIncoterms;
using Crosslog.Crossdesk360.Application.Features.Order.GetCarrierReturn;
using Crosslog.Crossdesk360.Application.Features.Order.GetDocument;
using Crosslog.Crossdesk360.Application.Features.Order.GetDocumentById;
using Crosslog.Crossdesk360.Application.Features.Order.GetLinkedOrders;
using Crosslog.Crossdesk360.Application.Features.Order.GetLogisticProcedures;
using Crosslog.Crossdesk360.Application.Features.Order.GetNatureLitige;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderDocumentPdf;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderEvents;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderLines;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderLitiges;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderNatures;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Order.GetPackProductDetail;
using Crosslog.Crossdesk360.Application.Features.Order.GetPacks;
using Crosslog.Crossdesk360.Application.Features.Order.GetPacksForClaim;
using Crosslog.Crossdesk360.Application.Features.Order.GetParameter;
using Crosslog.Crossdesk360.Application.Features.Order.GetSerials;
using Crosslog.Crossdesk360.Application.Features.Order.GetTvaCodes;
using Crosslog.Crossdesk360.Application.Features.Order.PrintSingleDocument;
using Crosslog.Crossdesk360.Application.Features.Order.RePrint;
using Crosslog.Crossdesk360.Application.Features.Order.Resend;
using Crosslog.Crossdesk360.Application.Features.Order.SetOrderLock;
using Crosslog.Crossdesk360.Application.Features.Order.UpdateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.ValidateProductLots;
using Crosslog.Crossdesk360.Application.Features.Toolbar.GlobalOrderSearch;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/order")]
    [ApiController]
    public class OrderController(IMediator mediator, IWebHostEnvironment env) : ApiControllerBase
    {
        [Authorize]
        [HttpPost("get-orders")]
        public async Task<IActionResult> GetOrders([FromBody] GetOrdersQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-customer-order")]
        public async Task<IActionResult> GetCustomerOrder([FromQuery] GetByOrderNumberQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-document")]
        public async Task<IActionResult> GetDocument([FromQuery] GetDocumentQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-parameter")]
        public async Task<IActionResult> GetParameter([FromQuery] GetParameterQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-packs")]
        public async Task<IActionResult> GetPacks([FromQuery] GetPacksQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-order-lines")]
        public async Task<IActionResult> GetOrderLines([FromQuery] GetOrderLinesQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-order-events")]
        public async Task<IActionResult> GetOrderEvents([FromQuery] GetOrderEventsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-order-litiges")]
        public async Task<IActionResult> GetOrderLitiges([FromQuery] GetOrderLitigesQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-linked-orders")]
        public async Task<IActionResult> GetLinkedOrders([FromQuery] GetLinkedOrdersQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-logistics-procedures")]
        public async Task<IActionResult> GetLogisticProcedures([FromQuery] GetLogisticProceduresQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-carrier-incoterms")]
        public async Task<IActionResult> GetCarrierIncoterms([FromQuery] GetCarrierIncotermsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [Authorize]
        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-order-natures")]
        public async Task<IActionResult> GetOrderNatures([FromQuery] GetOrderNaturesQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-tva-codes")]
        public async Task<IActionResult> GetTvaCodes([FromQuery] GetTvaCodesQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-pack-product-detail")]
        public async Task<IActionResult> GetPackProductDetail([FromQuery] GetPackProductDetailQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("generate-pack-weight-proof")]
        public async Task<IActionResult> GeneratePackWeightProof([FromQuery] GeneratePackWeightProofQuery query)
        {
            byte[] pdf = await mediator.Send(query);
            return File(pdf, "application/pdf", "WeightProof.pdf");
        }

        [HttpPost("anonymize-customer-order")]
        public async Task<IActionResult> AnonymizeCustomerOrder([FromBody] AnonymizeCustomerOrderCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpPost("set-order-lock")]
        public async Task<IActionResult> SetOrderLock([FromBody] SetOrderLockCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpPost("add-comment")]
        public async Task<IActionResult> AddComment([FromBody] AddCommentCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("update-order")]
        public async Task<IActionResult> UpdateOrder([FromBody] UpdateOrderCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("cancel-order")]
        public async Task<IActionResult> CancelOrder([FromBody] CancelOrderCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-nature-litige")]
        public async Task<IActionResult> GetNatureLitige([FromQuery] GetNatureLitigeQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpPost("create-litige")]
        public async Task<IActionResult> CreateLitige([FromBody] CreateLitigeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-packs-for-claim")]
        public async Task<IActionResult> GetPacksForClaim([FromQuery] GetPacksForClaimQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-products-by-label")]
        public async Task<IActionResult> GetProductsByLabel([FromQuery] GetProductsByLabelQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-serials")]
        public async Task<IActionResult> GetSerials([FromQuery] GetSerialsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpDelete("delete-serial")]
        public async Task<IActionResult> DeleteSerial([FromQuery] DeleteSerialCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("add-serial")]
        public async Task<IActionResult> AddSerial([FromBody] AddSerialCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-available-product-lots")]
        public async Task<IActionResult> GetAvailableProductLots([FromQuery] GetAvailableProductLotsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("validate-product-lots")]
        public async Task<IActionResult> ValidateProductLots([FromBody] ValidateProductLotsCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("cancel-pack")]
        public async Task<IActionResult> CancelPack([FromBody] CancelPackCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpPost("print-single-document")]
        public async Task<IActionResult> PrintSingleDocument([FromBody] PrintSingleDocumentCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-order-document-pdf")]
        public async Task<IActionResult> GetOrderDocumentPdf([FromQuery] GetOrderDocumentPdfQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("reprint")]
        public async Task<IActionResult> RePrint([FromBody] RePrintCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-document-by-id")]
        public async Task<IActionResult> GetDocumentById([FromQuery] GetDocumentByIdQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("cancel-packs")]
        public async Task<IActionResult> CancelPacks([FromBody] CancelPacksCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-carrier-return")]
        public async Task<IActionResult> GetCarrierReturn([FromQuery] GetCarrierReturnQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("generate-return-label")]
        public async Task<IActionResult> GenerateReturnLabel([FromBody] GenerateReturnLabelCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-order-number")]
        public async Task<IActionResult> GetOrderNumber([FromQuery] GetOrderNumberQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("resend")]
        public async Task<IActionResult> Resend([FromBody] ResendCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("global-order-search")]
        public async Task<IActionResult> GlobalOrderSearch([FromQuery] GlobalOrderSearchQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
    }
}
