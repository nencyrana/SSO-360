using Crosslog.Crossdesk360.Application.Features.ProductSheet.AddQuantiteRebus;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.CreateSortingVerificationForProductCode;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.DestructQuantiteRebus;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.GetCustomersForWarehouse;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.GetProductLotRetail;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.GetProductSheetDDL;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.GetStockVerificationList;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.GetVerificationGroup;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.GetVerificationGroupForProduct;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementCibleTextChanged;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementSourceTextChange;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementTextChange;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleLocationTextChangeProductVerify;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleLotTextChangeProductVerify;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleProductTextChange;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.IsProductOpen;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.ProductCodeTextChangeProductVerify;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.RemoveQuantiteRebus;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.TerminateSortingVerification;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.UpdateProductForProductSheet;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.UpdateProductLot;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.ValidateProductVerification;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/product-sheet")]
    [ApiController]
    [Authorize]
    public class ProductSheetController(IMediator mediator) : ApiControllerBase
    {
        [HttpGet("product-sheet-ddl")]
        public async Task<IActionResult> GetProductSheetDDL([FromQuery] ProductSheetDDLQuery query, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("handle-product-text-change")]
        public async Task<IActionResult> HandleProductTextChange([FromQuery] HandleProductTextChangeQuery query, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("handle-emplacement-text-change")]
        public async Task<IActionResult> HandleEmplacementTextChange([FromQuery] HandleEmplacementTextChangeQuery query, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("add-quantite-rebus")]
        public async Task<IActionResult> AddQuantiteRebus([FromBody] AddQuantiteRebusCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("remove-quantite-rebus")]
        public async Task<IActionResult> RemoveQuantiteRebus([FromBody] RemoveQuantiteRebusCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("destruct-quantite-rebus")]
        public async Task<IActionResult> DestructQuantiteRebus([FromBody] DestructQuantiteRebusCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("create-sorting-verification-for-product-code")]
        public async Task<IActionResult> CreateSortingVerificationForProductCode([FromBody] CreateSortingVerificationForProductCodeCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("handle-emplacement-source-text-change")]
        public async Task<IActionResult> HandleEmplacementSourceTextChange([FromBody] HandleEmplacementSourceTextChangeCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("handle-emplacement-cible-text-changed")]
        public async Task<IActionResult> HandleEmplacementCibleTextChanged([FromBody] HandleEmplacementCibleTextChangedCommand command,CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-verification-group-for-product")]
        public async Task<IActionResult> GetVerificationGroupForProduct([FromQuery] GetVerificationGroupForProductQuery query,CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("product-code-text-change-verify")]
        public async Task<IActionResult> ProductCodeTextChangeProductVerify([FromQuery] ProductCodeTextChangeProductVerifyQuery query,CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-stock-verification-list")]
        public async Task<IActionResult> GetStockVerificationList([FromQuery] GetStockVerificationListQuery query, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query, cancellationToken));
        }
        [HttpPost("validate-product-verification")]
        public async Task<IActionResult> ValidateProductVerification([FromBody] ValidateProductVerificationCommand command,CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }
        [HttpPost("terminate-sorting-verification")]
        public async Task<IActionResult> TerminateSortingVerification([FromBody] TerminateSortingVerificationCommand command,CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }
        [HttpPost("handle-location-text-change-product-verify")]
        public async Task<IActionResult> HandleLocationTextChangeProductVerify([FromBody] HandleLocationTextChangeProductVerifyCommand command,
        CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }
        [HttpPost("handle-lot-text-change-product-verify")]
        public async Task<IActionResult> HandleLotTextChangeProductVerify([FromBody] HandleLotTextChangeProductVerifyQuery query,CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query, cancellationToken));
        }
        [HttpGet("get-customers-for-warehouse")]
        public async Task<IActionResult> GetCustomersForWarehouse([FromQuery] GetCustomersForWarehouseQuery query,CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query, cancellationToken));
        }
        [HttpGet("get-verification-group")]
        public async Task<IActionResult> GetVerificationGroup([FromQuery] GetVerificationGroupQuery query, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query, cancellationToken));
        }
        [HttpPost("update-product-for-product-sheet")]
        public async Task<IActionResult> UpdateProductForProductSheet([FromBody] UpdateProductForProductSheetCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }
        [HttpGet("is-product-open")]
        public async Task<IActionResult> IsProductOpen([FromQuery] IsProductOpenQuery query, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query, cancellationToken));
        }
        [HttpPost("update-product-lot")]
        public async Task<IActionResult> UpdateProductLot([FromBody] UpdateProductLotCommand command, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(command, cancellationToken));
        }
        [HttpGet("get-product-lot-retail")]
        public async Task<IActionResult> GetProductLotRetail([FromQuery] GetProductLotRetailQuery query, CancellationToken cancellationToken)
        {
            return ApiResult(await mediator.Send(query, cancellationToken));
        }

    }
}
