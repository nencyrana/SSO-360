using Crosslog.Crossdesk360.Application.Features.Product.AddProductBarCodes;
using Crosslog.Crossdesk360.Application.Features.Product.AddProductVariant;
using Crosslog.Crossdesk360.Application.Features.Product.AddUpdateMappingRecords;
using Crosslog.Crossdesk360.Application.Features.Product.CreateProduct;
using Crosslog.Crossdesk360.Application.Features.Product.DeleteProductBarCode;
using Crosslog.Crossdesk360.Application.Features.Product.DeleteProductVariant;
using Crosslog.Crossdesk360.Application.Features.Product.GetBundleContent;
using Crosslog.Crossdesk360.Application.Features.Product.GetByCode;
using Crosslog.Crossdesk360.Application.Features.Product.GetDataForSubstitution;
using Crosslog.Crossdesk360.Application.Features.Product.GetDropdownData;
using Crosslog.Crossdesk360.Application.Features.Product.GetImportModel;
using Crosslog.Crossdesk360.Application.Features.Product.GetMapping.Crosslog.Crossdesk360.Application.Features.Mapping.Get;
using Crosslog.Crossdesk360.Application.Features.Product.GetMappingFields;
using Crosslog.Crossdesk360.Application.Features.Product.GetOrdersPicking;
using Crosslog.Crossdesk360.Application.Features.Product.GetProductBarCodes;
using Crosslog.Crossdesk360.Application.Features.Product.GetProductList;
using Crosslog.Crossdesk360.Application.Features.Product.GetProductLots;
using Crosslog.Crossdesk360.Application.Features.Product.GetStatistics;
using Crosslog.Crossdesk360.Application.Features.Product.GetStockMovement;
using Crosslog.Crossdesk360.Application.Features.Product.GetStockMovementExport;
using Crosslog.Crossdesk360.Application.Features.Product.ImportProducts;
using Crosslog.Crossdesk360.Application.Features.Product.StockSynchronize;
using Crosslog.Crossdesk360.Application.Features.Product.SubstituteProduct;
using Crosslog.Crossdesk360.Application.Features.Product.UpdateProduct;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/product")]
    [Authorize]
    [ApiController]
    public class ProductController(IMediator mediator) : ApiControllerBase
    {
        [HttpGet("get-by-code")]
        public async Task<IActionResult> GetByCode([FromQuery] GetProductByCodeQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-product-lines")]
        public async Task<IActionResult> GetProductLines([FromQuery] GetProductLinesQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpPost("create-product")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpGet("get-product-search-dropdown-data")]
        public async Task<IActionResult> GetProductDropdownData([FromQuery] GetProductDropdownDataQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("add-product-variant")]
        public async Task<IActionResult> AddProductVariant([FromBody] AddProductVariantCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpDelete("delete-product-variant")]
        public async Task<IActionResult> DeleteProductVariant([FromQuery] DeleteProductVariantQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("update-product")]
        public async Task<IActionResult> UpdateProduct([FromBody] UpdateProductCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("get-product-list")]
        public async Task<IActionResult> GetProductList([FromBody] GetProductListQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-product-tabs-information")]
        public async Task<IActionResult> GetProductTabsInformation([FromQuery] GetProductTabsInformationQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-import-model")]
        public async Task<IActionResult> GetImportModel([FromQuery] GetImportModelQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("import-products")]
        public async Task<IActionResult> ImportProducts([FromForm] ImportProductsCommand command)
        {
            return ApiResult((await mediator.Send(command)));
        }

        [HttpPost("add-update-mapping-records")]
        public async Task<IActionResult> AddUpdateMappingRecords([FromBody] AddUpdateMappingRecordsCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-mapping-fields")]
        public async Task<IActionResult> GetMappingFields([FromQuery] GetMappingFieldsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-mapping")]
        public async Task<IActionResult> GetMapping([FromQuery] GetMappingQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpPost("get-stock-movement-export")]
        public async Task<IActionResult> GetStockMovementExport([FromBody] GetStockMovementExportQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpPost("stock-synchronize")]
        public async Task<IActionResult> StockSynchronize([FromBody] StockSynchronizeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpGet("get-stock-movements")]
        public async Task<IActionResult> GetStockMovements([FromQuery] GetStockMovementsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-orders-picking")]
        public async Task<IActionResult> GetOrdersPicking([FromQuery] GetOrdersPickingQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-product-statistics")]
        public async Task<IActionResult> GetProductStatistics([FromQuery] GetProductStatisticsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-product-lots")]
        public async Task<IActionResult> GetProductLots([FromQuery] GetProductLotsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-product-bar-codes")]
        public async Task<IActionResult> GetProductBarCodes([FromQuery] GetProductBarCodesQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpPost("add-product-bar-codes")]
        public async Task<IActionResult> AddProductBarCodes([FromBody] AddProductBarCodesCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpPost("delete-product-bar-code")]
        public async Task<IActionResult> DeleteProductBarCode([FromBody] DeleteProductBarCodeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpGet("get-data-for-substitution")]
        public async Task<IActionResult> GetDataForSubstitution([FromQuery] GetDataForSubstitutionQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpPost("substitute-product")]
        public async Task<IActionResult> SubstituteProduct([FromBody] SubstituteProductCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
    }
}
