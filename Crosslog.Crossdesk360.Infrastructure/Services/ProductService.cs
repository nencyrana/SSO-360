#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Product.AddProductBarCodes;
using Crosslog.Crossdesk360.Application.Features.Product.AddProductVariant;
using Crosslog.Crossdesk360.Application.Features.Product.DeleteProductVariant;
using Crosslog.Crossdesk360.Application.Features.Product.GetBundleContent;
using Crosslog.Crossdesk360.Application.Features.Product.GetDataForSubstitution;
using Crosslog.Crossdesk360.Application.Features.Product.GetOrdersPicking;
using Crosslog.Crossdesk360.Application.Features.Product.GetProductDropdownData;
using Crosslog.Crossdesk360.Application.Features.Product.GetProductLines;
using Crosslog.Crossdesk360.Application.Features.Product.GetProductList;
using Crosslog.Crossdesk360.Application.Features.Product.GetProductLotCode;
using Crosslog.Crossdesk360.Application.Features.Product.GetStatistics;
using Crosslog.Crossdesk360.Application.Features.Product.GetStockMovement;
using Crosslog.Crossdesk360.Application.Features.Product.GetStockMovementExport;
using Crosslog.Crossdesk360.Application.Features.Product.SubstituteProduct;
using Crosslog.Crossdesk360.Application.SqlQueryBuilders;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Models.CrossFlow;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ProductService(IGlobalCustomerRepository repository,
            IUserContext userContext,
            IMessageService messageService,
            IToolsService toolService,
            ICustomExceptionService customExceptionService,
            ICrossFlowRepository crossFlowRepository,
            IMailService mailService
        ) : IProductService
    {
        public int GetDangerousGoodsByProductNature(string productNature, int currentDangerousGoods)
        {
            return ProductHelper.GetProductNatureType(productNature) switch
            {
                ProductNatureType.Dangereux => 1,
                ProductNatureType.DangereuxEQ when currentDangerousGoods != 1 => 2,
                _ => currentDangerousGoods
            };
        }

        public async Task<Product> GetProductByIdAsync(int productId)
        {
            Product? product = await repository.GetQuery<Product>().FirstOrDefaultAsync(x => x.ProductId == productId);
            if (product == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductNotFound);
            }
            return product!;
        }
    
        public async Task<GetProductDropdownResult> GetProductDropdownDataAsync(CancellationToken ctx = default)
        {
            List<ItemListResult> lifeCycles = await repository.GetQuery<ProductLifecycle>()
                .Select(x => new ItemListResult(x.Name, x.Code))
                .ToListAsync(ctx);

            List<ItemListResult> productTypes = await repository.GetQuery<ProductType>()
                .Select(x => new ItemListResult(x.Name, x.Code))
                .ToListAsync(ctx);

            List<ItemListResult> productCategories = await repository.GetQuery<CategoryType>()
                .Select(x => new ItemListResult(x.Name, x.Code.ToString(CultureInfo.InvariantCulture)))
                .ToListAsync(ctx);

            List<ItemListResult> TvaCodes = await repository.GetQuery<TaxRate>().Where(tr => tr.ShowOrder > 0)
                           .OrderBy(tr => tr.ShowOrder)
                           .Select(tr => new ItemListResult
                           {
                               Id = tr.Code,
                               Label = tr.DefaultRate.ToString(CultureInfo.InvariantCulture),
                           }).ToListAsync(ctx);

            GetProductDropdownResult dropdownData = new GetProductDropdownResult
            {
                LifeCycles = lifeCycles,
                ProductTypes = productTypes,
                ProductCategories = productCategories,
                TvaCodes = TvaCodes
            };
            return dropdownData;
        }

        public async Task AddProductVariantAsync(AddProductVariantCommand command, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            ProductVariant variant = new ProductVariant
            {
                CustomerId = customerId,
                ProductCode = command?.ProductCode,
                ProductVariantCode = command?.ProductVariantCode ?? string.Empty,
                Label = command?.ProductVariantLabel ?? string.Empty,
                Quantity = command?.Quantity ?? 0
            };
            await repository.AddAsync<ProductVariant>(variant, cancellationToken: ctx);
        }

        public async Task<bool> DeleteProductVariantAsync(DeleteProductVariantQuery query, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            ProductVariant? productVariant = await repository.GetQuery<ProductVariant>()
                .FirstOrDefaultAsync(x => x.CustomerId == customerId && x.ProductVariantId == query.ProductVariantId, cancellationToken);

            if (productVariant == null)
            {
                return false;
            }
            await repository.DeleteAsync<ProductVariant>(productVariant.ProductVariantId, cancellationToken: cancellationToken);
            return true;
        }

        public async Task UpdateProductAsync(ProductResult product, bool userInterface, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            ProductResult? originalProduct = await GetProductByProductCodeAsync(product.ProductCode, customerId, ctx);

            if (originalProduct == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductNotExist, ctx);

            // Fallback assignments
            product.ProductAssortmentId ??= product.ProductAssortmentId == 0 ? originalProduct.ProductAssortmentId : product.ProductAssortmentId;

            if (product.ProductBillingTypeId is null or 0)
                product.ProductBillingTypeId = originalProduct.ProductBillingTypeId;

            if (product.ProductSupplierId is null or 0)
                product.ProductSupplierId = originalProduct.ProductSupplierId;



            product.CalculatedWeight = product.CalculatedWeight == 0 ? originalProduct.CalculatedWeight : product.CalculatedWeight;
            product.ProductBillingType = originalProduct.ProductBillingType;
            product.BarCode ??= originalProduct.BarCode;
            product.ProductCodeExternal ??= originalProduct.ProductCodeExternal;
            product.ProductCodeSecondary ??= originalProduct.ProductCodeSecondary;
            product.CustomsNomenclature ??= originalProduct.CustomsNomenclature;
            product.OriginCountry ??= originalProduct.OriginCountry;
            product.SecurityQuantity = originalProduct.SecurityQuantity;
            product.Model = string.IsNullOrEmpty(product.Model) ? originalProduct.Model : product.Model;
            product.Family = string.IsNullOrEmpty(product.Family) ? originalProduct.Family : product.Family;

            if (!userInterface)
            {
                if (product.AlertThreshold == 0)
                    product.AlertThreshold = originalProduct.AlertThreshold;

                if (product.AlertThreshold == -1)
                    product.AlertThreshold = 0;
            }

            await PrepareProductAsync(customerId, product, originalProduct, ctx);

            Product? mappedProduct = ProductHelper.MapProductResultToProduct(product);
            mappedProduct!.CustomerId = customerId;

            await repository.UpdateAsync<Product>(mappedProduct, false ,cancellationToken: ctx);

            // Handle bundles
            if (product.ProductBundles?.Count > 0)
            {
                var bundles = await repository
                             .GetQuery<ProductBundle>()
                             .Where(x => x.CustomerId == customerId && x.Code == product.ProductCode)
                             .ToListAsync(ctx);

                if (bundles.Count > 0)
                    await repository.RemoveRangeAsync(bundles, saveChanges: false ,ctx);

                product.ProductBundles.ForEach(b =>
                {
                    b.CustomerId = customerId;
                    b.Code = product.ProductCode ?? string.Empty;
                });

                await repository.AddRangeAsync(product.ProductBundles, false, ctx);
            }

            // Handle variants
            if (product.ProductVariants?.Count > 0)
            {
                foreach (ProductVariant variant in product.ProductVariants)
                {
                    ProductVariant? existing = await repository.GetQuery<ProductVariant>()
                        .FirstOrDefaultAsync(v =>
                            v.CustomerId == customerId &&
                            v.ProductCode == product.ProductCode &&
                            v.ProductVariantCode == variant.ProductVariantCode,ctx);

                    if (existing != null)
                    {
                        existing.Label = variant.Label;
                        existing.Quantity = variant.Quantity;
                        await repository.UpdateAsync(existing,false, cancellationToken: ctx);
                    }
                    else
                    {
                        variant.CustomerId = customerId;
                        variant.ProductCode = product.ProductCode;
                        await repository.AddAsync(variant, false, cancellationToken: ctx);
                    }
                }
            }
            await repository.SaveChangesAsync(ctx);
        }

        public async Task<ProductResult?> GetProductByProductCodeAsync(string? productCode, int customerId, CancellationToken cancellationToken = default)
        {
            var parameters = new
            {
                CustomerId = customerId,
                ProductCode = productCode ?? string.Empty
            };

            Product? product = await repository.GetSqlQuery<Product>(OrderQueries.SQL_PRODUCT_GET,
                            new MySqlParameter("CustomerId", parameters.CustomerId),
                            new MySqlParameter("ProductCode", parameters.ProductCode)).FirstOrDefaultAsync(cancellationToken);
            ProductResult? productResult = ProductHelper.MapProductToProductResult(product!);
            return productResult;
        }

        public async Task PrepareProductAsync(int customerId, ProductResult productResult, ProductResult originalProductResult, CancellationToken cancellationToken = default)
        {
            await ValidateIdentifiantAsync(productResult.ProductCode!);

            if (string.IsNullOrEmpty(productResult.ProductCode))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductCodeMandatory, cancellationToken);
            
            if (!string.IsNullOrEmpty(productResult.ProductCodeExternal))
            {
                await ValidateIdentifiantProductCodeExternal(productResult.ProductCodeExternal, cancellationToken);
                productResult.ProductCodeExternal = productResult.ProductCodeExternal.Trim();
            }
            else productResult.ProductCodeExternal = string.Empty;

            productResult.ProductCode = productResult.ProductCode.Trim();
            productResult.BarCode = productResult.BarCode?.Trim()!;
            productResult.ProductCodeSecondary = productResult.ProductCodeSecondary?.Trim()!;
            productResult.BarCodeInternal = productResult.BarCodeInternal?.Trim()!;
            productResult.ProductLifeCycleCode ??= "0";
            productResult.CategoryTypeCode ??= "0";
            productResult.Nature ??= "0";
            productResult.ProductType ??= "P";

            if (productResult.TvaRate > 0 && productResult.CodeTVA == 0) productResult.CodeTVA = (int)await GetTvaCodeByTvaRateAsync(productResult.TvaRate, cancellationToken);
            
            if (string.IsNullOrEmpty(productResult.Title)) 
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.WordingMandatory, cancellationToken);
            
            if (productResult.UnitPriceTTC < 0 || productResult.UnitPurchasePrice < 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PriceNotNegative, cancellationToken);

            if (originalProductResult != null && !string.Equals(productResult.ProductType, originalProductResult.ProductType, StringComparison.OrdinalIgnoreCase))
            {
                bool existsInOrder = await repository.GetQuery<OrderLine>().AnyAsync(ol => ol.CustomerId == customerId && ol.ProductCode == productResult.ProductCode, cancellationToken);

                if (existsInOrder)
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductChangeNotPossible, cancellationToken);
            }

            bool hasBundles = productResult.ProductBundles?.Count > 0;
            if (productResult.ProductType == "B" && !hasBundles)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BundleComponentsMandatory, cancellationToken);
            }
            else if (productResult.ProductType != "B" && hasBundles)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BundleComponentsProhibitedPhysicalProduct, cancellationToken);
            }

            if (productResult.ProductBundles?.Count > 0)
            {
                List<string?> bundleProductCodes = productResult.ProductBundles
                   .Select(pb => pb.ProductCode)
                   .Where(code => !string.IsNullOrEmpty(code))
                   .Distinct()
                   .ToList();

                List<string?> existingProductCodes = await repository.GetQuery<Product>()
                    .AsNoTracking()
                    .Where(p => p.CustomerId == customerId && p.Type == 'P' && bundleProductCodes.Contains(p.ProductCode))
                    .Select(p => p.ProductCode)
                    .ToListAsync(cancellationToken);

                HashSet<string> existingCodesSet = new HashSet<string>(existingProductCodes);

                foreach (ProductBundle productBundle in productResult.ProductBundles)
                {
                    if (!existingCodesSet.Contains(productBundle.ProductCode))
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BundleComponentDoesNotExist, cancellationToken);
                }
            }
            if (!string.IsNullOrEmpty(productResult.CustomsNomenclature))
                productResult.CustomsNomenclature = Regex.Replace(productResult.CustomsNomenclature, @"[.\-\s]", string.Empty);

            await GetAndUpdateProductBarcodeInternalAsync(productResult.ProductCode, productResult.ProductCode, ClientErrors.ProductCodeAlreadyUsed, customerId, cancellationToken);
            
            await GetAndUpdateProductBarcodeInternalAsync(productResult.BarCode, productResult.ProductCode, ClientErrors.BarCodeAlreadyUsed, customerId, cancellationToken);
            
            await GetAndUpdateProductBarcodeInternalAsync(productResult.ProductCodeExternal, productResult.ProductCode, ClientErrors.SupplierReferenceAlreadyUsed, customerId, cancellationToken);
            
            if (originalProductResult != null)
                await ManageProductLotAsync(customerId, productResult, originalProductResult, cancellationToken);

            switch (ProductHelper.GetProductNatureType(productResult.Nature))
            {
                case ProductNatureType.Dangereux:
                    await CheckProductDangerousFields(productResult);
                    break;
                case ProductNatureType.DangereuxEQ:
                    await CheckProductDangerousEQFields(productResult);
                    break;
            }

            if (!string.IsNullOrEmpty(productResult.SupplierCode))
            {
                ProductSupplier productSupplier = new ProductSupplier
                {
                    Code = productResult.SupplierCode,
                    Name = productResult.SupplierName ?? string.Empty,
                    Address1 = productResult.SupplierAddress1 ?? string.Empty,
                    Address2 = productResult.SupplierAddress2 ?? string.Empty,
                    Address3 = productResult.SupplierAddress3 ?? string.Empty,
                    ZipCode = productResult.SupplierZipCode ?? string.Empty,
                    City = productResult.SupplierCity ?? string.Empty
                };

                int? countryId = await repository.GetQuery<Country>()
                    .Where(c => c.Code == productResult.SupplierCountryCode)
                    .Select(c => (int?)c.CountryId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (countryId > 0)
                {
                    productSupplier.CountryId = countryId ?? 0;

                    int? provinceId = await repository.GetQuery<Province>()
                        .Where(p => p.Code == productResult.SupplierProvinceCode && p.CountryId == countryId)
                        .Select(p => (int?)p.ProvinceId)
                        .FirstOrDefaultAsync(cancellationToken);
                    
                    if (provinceId > 0)
                    {
                        productSupplier.ProvinceId = provinceId;
                    }
                }
                else
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidSupplierCountryCode, cancellationToken);
                }

                if (originalProductResult?.ProductSupplierId != null)
                {
                    productSupplier.ProductSupplierId = (int)originalProductResult.ProductSupplierId;
                    productResult.ProductSupplierId = productSupplier.ProductSupplierId;
                    await repository.UpdateAsync(productSupplier, cancellationToken: cancellationToken);
                }
                else
                {
                    await repository.AddAsync(productSupplier, cancellationToken: cancellationToken);
                    productResult.ProductSupplierId = productSupplier.ProductSupplierId;
                }
            }

        }

        public async Task<int?> GetTvaCodeByTvaRateAsync(decimal? tvaRate, CancellationToken cancellationToken = default)
        {
            string? code = await repository.GetQuery<TaxRate>()
               .Where(tr => tr.DefaultRate == tvaRate)
               .Select(tr => tr.Code)
               .FirstOrDefaultAsync(cancellationToken);

            return string.IsNullOrEmpty(code) ? int.Parse(code, CultureInfo.InvariantCulture) : 0;
        }

        public async Task ValidateIdentifiantAsync(string identifiant)
        {
            if (identifiant.Trim() != identifiant)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SpaceStartEndprohibited);
            }

            if (!Regex.IsMatch(identifiant, @"^[A-Za-z0-9 \\\/_-]+$", RegexOptions.IgnoreCase))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SpecialCharacterProhibitted);
            }
        }

        public async Task<List<ProductSearchEFQueryResult>> GetProductListAsync(GetProductListQuery query, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string? productCode = string.Empty;
            if (!string.IsNullOrEmpty(query.ProductAnyCode))
            {
                productCode = await toolService.GetProductCodeAsync(customerId, query.ProductAnyCode, cancellationToken);
            }
            productCode = !string.IsNullOrEmpty(productCode) ? productCode : query.ProductAnyCode;
            return await GetProductSearchAsync(customerId, productCode, query, cancellationToken);
        }

        public async Task<GetProductTabsInformationResult> GetProductTabsInformationAsync(GetProductTabsInformationQuery query, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;

            IQueryable<Product> productQuery = repository.GetQuery<Product>().Where(p => p.CustomerId == customerId && p.ProductCode == query.ProductCode);
            IQueryable<TaxRate> taxRateQuery = repository.GetQuery<TaxRate>();
            ProductResult? productInfo = await (from p in productQuery
                                                join t in taxRateQuery
                                                    on p.TvaCode.ToString() equals t.Code into pt
                                                from t in pt.DefaultIfEmpty()
                                                select new ProductResult
                                                {
                                                    ProductId = p.ProductId,
                                                    ProductCode = p.ProductCode ?? string.Empty,
                                                    ProductCodeSecondary = p.ProductCodeSecondary ?? string.Empty,
                                                    BarCode = p.BarCode ?? string.Empty,
                                                    BarCodeInternal = p.BarCodeInternal ?? string.Empty,
                                                    Title = p.ProductName ?? string.Empty,
                                                    ProductTypeCategory = p.CategoryTypeCode.ToString(CultureInfo.InvariantCulture),
                                                    ProductCodeExternal = p.ExternalCode,
                                                    PreparationInstruction = p.PreparationInstruction,
                                                    CalculatedWeight = p.CalculatedWeight ,
                                                    CodeTVA = p.TvaCode ,
                                                    TvaRate = t != null ? t.DefaultRate : 0,
                                                    UnitPriceTTC = p.UnitPriceIncludingTva ?? 0,
                                                    Weight = p.Weight,
                                                    Height = p.Height ,
                                                    Width = p.Width,
                                                    Length = p.Length,
                                                    AlcoholVolume = p.AlcoholVolume,
                                                    GasVolume = p.GasVolume,
                                                    Quantity = p.Quantity,
                                                    SecurityQuantity = p.SecurityQuantity,
                                                    QuantityReserve = p.ReservedQuantity,
                                                    QuantityRebut = p.RubbishQuantity,
                                                    QuantityReceipt = p.ReceiptQuantity,
                                                    ProductType = p.Type.ToString() ?? string.Empty,
                                                    ProductLifeCycleCode = p.ProductLifeCycleCode,
                                                    CategoryTypeCode = p.CategoryTypeCode.ToString(CultureInfo.InvariantCulture),
                                                    Comment = p.Description ?? string.Empty,
                                                    AlertThreshold = p.AlertThreshold ,
                                                    PictureUrl = p.PictureUrl ?? string.Empty,
                                                    HaveLot = p.LotManaged == 1,
                                                    Family = p.Family,
                                                    Model = p.Model ?? string.Empty,
                                                    Size = p.Size ?? string.Empty,
                                                    Color = p.Color ?? string.Empty,
                                                    MultiPack = p.MultiPack == 1,
                                                    SerialNumber = p.SerialNumber == 1,
                                                    CustomsNomenclature = p.CustomsNomenclature,
                                                    OriginCountry = p.OriginCountry,
                                                    Reconditioning = p.Reconditioning,
                                                    SupplierName = p.Supplier ?? string.Empty,
                                                    ExpiredDay = p.ExpiredDay ?? 0,
                                                    ProductAssortmentId = p.ProductAssortmentId,
                                                    DangerousIdentificationNumber = p.DangerousIdentificationNumber,
                                                    DangerousPackingInstruction = p.DangerousPackingInstruction,
                                                    DangerousRiskSymbol = p.DangerousRiskSymbol,
                                                    DangerousTechnicalName = p.DangerousTechnicalName,
                                                    ProductSupplierId = p.ProductSupplierId,
                                                    Description = p.Description,
                                                    ProductBillingTypeId = p.ProductBillingTypeId
                                                }).FirstOrDefaultAsync(cancellationToken);

            productInfo!.Besoin = await GetProductBesoinAsync(customerId, productInfo!.ProductCode, cancellationToken);


            List<GetOrdersForProductResult> orders = await repository.GetSqlQuery<GetOrdersForProductResult>(ProductQueries.SQL_ORDER_FOR_PRODUCT_GET,
                new MySqlParameter("@CustomerId", customerId),
                new MySqlParameter("@ProductCode", query.ProductCode)).ToListAsync(cancellationToken);

            List<GetProductVariantResult> variants = await repository.GetQuery<ProductVariant>()
             .Where(x => x.CustomerId == customerId && x.ProductCode == query.ProductCode)
             .Select(x => new GetProductVariantResult
             {
                 ProductVariantId = x.ProductVariantId,
                 ProductCode = x.ProductCode ?? string.Empty,
                 ProductVariantCode = x.ProductVariantCode,
                 Label = x.Label,
                 Quantity = x.Quantity
             })
             .ToListAsync(cancellationToken);

            List<GetBundleContentResult> bundleContent = await (from pb in repository.GetQuery<ProductBundle>()
                                                                join p in repository.GetQuery<Product>()
                                                                    on new { pb.ProductCode, pb.CustomerId } equals new { p.ProductCode, p.CustomerId }
                                                                where pb.Code == query.ProductCode && pb.CustomerId == customerId
                                                                select new GetBundleContentResult
                                                                {
                                                                    Code = pb.ProductCode ?? string.Empty,
                                                                    ProductCode = p.ProductName ?? string.Empty,
                                                                    Quantity = pb.Quantity
                                                                }).ToListAsync(cancellationToken);

            return new GetProductTabsInformationResult()
            {
                ProductInformation = productInfo,
                GetOrdersForProductResult = orders,
                GetProductVariantResult = variants,
                GetBundleContentResult = bundleContent,
            };
        }

        public async Task<bool> CreateProductAsync(int customerId, ProductResult productResult, CancellationToken ctx = default)
        {
            ProductResult? originalProductResult = await GetProductByProductCodeAsync(productResult.ProductCode, customerId, ctx);

            if (originalProductResult != null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductAlreadyExsist, ctx);
            }
            await PrepareProductAsync(customerId, productResult, null, ctx);

            Product product = new Product
            {
                AlcoholVolume = productResult.AlcoholVolume,
                AlertThreshold = productResult.AlertThreshold,
                AvailabilityTypeCode = 0,
                BarCode = productResult.BarCode,
                BarCodeInternal = "",
                CalculatedWeight = productResult.CalculatedWeight,
                CategoryTypeCode = !string.IsNullOrEmpty(productResult.CategoryTypeCode) ? Convert.ToInt32(productResult.CategoryTypeCode
                , CultureInfo.InvariantCulture) : 0,
                Color = productResult.Color,
                Comment = "",
                CreatedDate = DateTime.Now,
                CustomerId = customerId,
                CustomsNomenclature = productResult.CustomsNomenclature,
                DangerousIdentificationNumber = productResult.DangerousIdentificationNumber,
                DangerousPackingInstruction = productResult.DangerousPackingInstruction,
                DangerousRiskSymbol = productResult.DangerousRiskSymbol,
                DangerousTechnicalName = productResult.DangerousTechnicalName,
                DefaultLocationType = "",
                Department = "",
                Description = productResult.Comment,
                ExpiredDay = productResult.ExpiredDay,
                ExternalCode = productResult.ProductCodeExternal ?? string.Empty,
                Family = productResult.Family,
                GasVolume = productResult.GasVolume,
                GaugeUnit = "KG",
                Height = productResult.Height,
                LastPickingDate = DateTime.Now,
                Length = productResult.Length,
                LotManaged = productResult.HaveLot ? 1 : 0,
                MidFactory = productResult.MidFactory,
                Model = productResult.Model,
                MultiPack = productResult.MultiPack != null && productResult.MultiPack == true ? 1 : 0,
                Nature = Convert.ToChar(productResult.Nature, CultureInfo.InvariantCulture),
                OriginCountry = productResult.OriginCountry,
                PackingTypeCode = "",
                PictureUrl = productResult.PictureUrl,
                PickingQuantity = 0,
                PreparationInstruction = productResult.PreparationInstruction,
                ProductAssortmentId = (productResult.ProductAssortmentId == 0) ? (int?)null : productResult.ProductAssortmentId,
                ProductBillingTypeId = (productResult.ProductBillingTypeId == 0) ? (int?)null : productResult.ProductBillingTypeId,
                ProductSupplierId = (productResult.ProductSupplierId == 0) ? (int?)null : productResult.ProductSupplierId,
                ProductCode = productResult.ProductCode,
                ProductCodeInformation = "",
                ProductCodeSecondary = productResult.ProductCodeSecondary,
                ProductLifeCycleCode = productResult.ProductLifeCycleCode ?? string.Empty,
                ProductName = productResult.Title,
                Quantity = 0,
                ReceiptFlag = '0', // Defaulted
                ReceiptQuantity = 0,
                ReceiptReserveQuantity = 0,
                ReceiptRubbishQuantity = 0,
                ReceiptTransfertQuantity = 0,
                Reconditioning = productResult.Reconditioning,
                ReservedQuantity = 0,
                ResupplyThreshold = 0,
                RubbishQuantity = 0,
                SecurityQuantity = productResult?.SecurityQuantity ?? 0,
                SerialNumber = productResult.SerialNumber ? 1 : 0,
                SerialNumberManagement = 0,
                Size = productResult.Size,
                SubFamily = productResult.SubFamily,
                Supplier = productResult.SupplierName,
                TvaCode = productResult.CodeTVA,
                Type = Convert.ToChar(productResult.ProductType, CultureInfo.InvariantCulture),
                UnitPriceIncludingTva = productResult.UnitPriceTTC,
                UnitPurchasePrice = productResult.UnitPurchasePrice,
                UpdatedDate = DateTime.Now,
                Volume = 0,
                WeeeAmount = 0,
                WarehouseCode = "", // Defaulted in SQL
                Weight = productResult.Weight,
                Width = productResult.Width
            };

            await repository.AddAsync(product, cancellationToken: ctx);

            if (productResult.ProductBundles?.Count > 0)
            {
                await repository.AddRangeAsync(productResult.ProductBundles, cancellationToken: ctx);
            }
            return true;
        }

        public async Task<byte[]?> GetStockMovementExportAsync(int customerId, GetStockMovementExportQuery query, CancellationToken cancellationToken)
        {
            SqlBuilder builder = ProductQueries.GetMovementForExportSQL(customerId, query.ProductCode, query.StartDate, query.EndDate);
            List<GetStockMovementExportResult> stockMovements = await repository.GetSqlQuery<GetStockMovementExportResult>(builder.ToSql(),
                                    builder.GetMySqlParams())
                                 .ToListAsync(cancellationToken);

            if (stockMovements.Count > 0)
            {
                StringBuilder sb = new();

                // Header
                sb.AppendLine("ProductCode,ProductName,DateMouvement,Titre,Operation,QuantityMovement,QuantityStock,MovementId");

                // Rows
                foreach (GetStockMovementExportResult item in stockMovements)
                {
                    sb.Append(item.ProductCode).Append(',')
                      .Append(item.ProductName).Append(',')
                      .Append(item.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)).Append(',')
                      .Append(item.Titre).Append(',')
                      .Append(item.Operation).Append(',')
                      .Append(item.QuantityMovement.ToString(CultureInfo.InvariantCulture)).Append(',')
                      .Append(item.QuantityStock.ToString(CultureInfo.InvariantCulture)).Append(',')
                      .Append(item.MovementId.ToString(CultureInfo.InvariantCulture)).AppendLine();
                }

                return Encoding.UTF8.GetBytes(sb.ToString());
            }
            return null;
        }

        public async Task<int> StockSynchronizeAsync(Guid customerGuid, int customerId, string saleName, CancellationToken cancellationToken)
        {
            // 1. Update old CrossFlow records as synchronized
            List<ProductCrossFlow> existingCrossFlowProducts = await crossFlowRepository.GetQuery<ProductCrossFlow>()
                .Where(x => x.CustomerId == customerGuid)
                .ToListAsync(cancellationToken);

            if (existingCrossFlowProducts.Count > 0)
            {
                foreach (ProductCrossFlow? product in existingCrossFlowProducts)
                    product.SynchronizedPrestashop = 1;

                await crossFlowRepository.UpdateRangeAsync(existingCrossFlowProducts, false, cancellationToken);
            }

            // 2. Get products related to current sale
            List<Product> products = await repository.GetQuery<Product>()
                .Where(x => x.CustomerId == customerId && x.Model == saleName)
                .ToListAsync(cancellationToken);

            if (products.Count == 0)
                return 0;

            List<string> secondaryCodes = products
                .Where(x => !string.IsNullOrEmpty(x.ProductCode))
                .Select(x => x.ProductCode!)
                .ToList();
            SqlBuilder sqlBuilder = SqlBuilder.FromRaw("ShopifyProductCombination")
                .Where<ShopifyProductCombinationEFQueryResult>(x =>
                    secondaryCodes.Contains(x.SecondaryCode) &&
                    x.Customerid == customerGuid);

            List<ShopifyProductCombinationEFQueryResult> shopifyCombinations = await crossFlowRepository
                .GetSqlQuery<ShopifyProductCombinationEFQueryResult>(
                    sqlBuilder.ToSql(), sqlBuilder.GetMySqlParams())
                .ToListAsync(cancellationToken);

            List<Guid> productCombinationIds = shopifyCombinations
                .Select(x => x.ProductCombinationId)
                .ToList();

            // 4. Update product combination quantities
            List<ProductCombination> productCombinations = await crossFlowRepository.GetQuery<ProductCombination>()
                .Where(x => productCombinationIds.Contains(x.ProductCombinationId))
                .ToListAsync(cancellationToken);

            foreach (ProductCombination? combination in productCombinations)
            {
                Product? product = products.Find(x => x.ProductCode == combination.SecondaryCode);
                if (product != null)
                    combination.Quantity = product.Quantity - product.ReservedQuantity;
            }

            await crossFlowRepository.UpdateRangeAsync(productCombinations, false, cancellationToken);

            // 5. Mark new CrossFlow records as not synchronized
            Guid[] productIds = productCombinations.Select(x => x.ProductId).ToArray();

            List<ProductCrossFlow> newCrossFlowProducts = await repository.GetQuery<ProductCrossFlow>()
                .Where(x => productIds.Contains(x.ProductId))
                .ToListAsync(cancellationToken);

            if (newCrossFlowProducts.Count > 0)
            {
                foreach (ProductCrossFlow? product in newCrossFlowProducts)
                    product.SynchronizedPrestashop = 0;

                await crossFlowRepository.UpdateRangeAsync(newCrossFlowProducts, false, cancellationToken);
            }

            await crossFlowRepository.SaveChangesAsync(cancellationToken);

            return products.Count;
        }

        public async Task<List<GetStockMovementResult>> GetStockMovementsAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            SqlBuilder builder = ProductQueries.GetStockMovemnetSQL(customerId, productCode);

            string sql = builder.ToSql().Replace("``", "", StringComparison.InvariantCulture);

            List<GetStockMovementResult> stockMovements = await repository.GetSqlQuery<GetStockMovementResult>(sql,
                                  builder.GetMySqlParams())
                                 .ToListAsync(cancellationToken);

            foreach (GetStockMovementResult? movement in stockMovements)
            {
                if (!string.IsNullOrEmpty(movement.LocationNumberTarget))
                {
                    movement.LocationNumber = $"{movement.LocationNumber} > {movement.LocationNumberTarget}";
                }

                if (movement.Title.StartsWith("Transfert", StringComparison.InvariantCulture))
                {
                    movement.Origine = movement.LocationNumberTarget ?? string.Empty;
                }
            }
            return stockMovements;
        }

        public async Task<List<DropdownResult>> GetOrdersPickingAsync(int customerId, GetOrdersPickingQuery request, CancellationToken cancellationToken)
        {
            SqlBuilder builder = ProductQueries.GetOrdersPickingSQL(customerId, request.BurstId, request.LocationCode, request.ProductCode);

            List<DropdownResult> ordersPickings = await repository.GetSqlQuery<DropdownResult>(builder.ToSql(), builder.GetMySqlParams()).ToListAsync(cancellationToken);

            return ordersPickings;
        }

        public async Task<List<GetProductStatisticsResult>> GetStatisticsAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            SqlBuilder builder = ProductQueries.GetProductStatisticsSQL(customerId, productCode);
            List<GetProductStatisticsResult> statistics = await repository.GetSqlQuery<GetProductStatisticsResult>(builder.ToSql(), builder.GetMySqlParams())
                                 .ToListAsync(cancellationToken);
            return statistics;
        }

        public async Task<List<GetProductLotsResult>> GetProductLotsAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            SqlBuilder builder = ProductQueries.GetProductLotsSQL(customerId, productCode);
            List<GetProductLotsResult> lots = await repository.GetSqlQuery<GetProductLotsResult>(builder.ToSql(), builder.GetMySqlParams()).ToListAsync(cancellationToken);
            return lots;
        }

        public async Task<List<DropdownResult>> GetProductBarCodesAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            SqlBuilder builder = ProductQueries.GetProductBarCodesSQL(customerId, productCode);
            List<DropdownResult> barcodes = await repository.GetSqlQuery<DropdownResult>(builder.ToSql(), builder.GetMySqlParams())
                                 .ToListAsync(cancellationToken);

            return barcodes;
        }

        public async Task<List<DropdownResult>> AddProductBarCodesAsync(int customerId, AddProductBarCodesCommand command, CancellationToken cancellationToken)
        {
            Product? product = await repository.GetQuery<Product>().AsNoTracking()
                          .FirstOrDefaultAsync(x => x.ProductCode == command.Code && x.CustomerId == customerId, cancellationToken);

            if (product == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoProductFound, cancellationToken);

            List<ProductBarCode> barcodes = new List<ProductBarCode>();
            foreach (string productBarCode in command.BarCodes)
            {
                string masterProductCode = await toolService.GetProductCodeAsync(customerId, productBarCode, cancellationToken);

                if (string.IsNullOrEmpty(masterProductCode))
                {
                    barcodes.Add(new ProductBarCode
                    {
                        ProductId = product!.ProductId,
                        BarCode = productBarCode
                    });
                }
                else if (masterProductCode == command.Code)
                {
                    Dictionary<string, string> errorParams = new Dictionary<string, string> { { "{product_code}", command.Code } };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BarCodeAlreadyExists, errorParams, cancellationToken);
                }
                else if (masterProductCode != command.Code)
                {
                    Dictionary<string, string> errorParams = new Dictionary<string, string> { { "{master_product_code}", masterProductCode } };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BarCodeAlreadyAssigned, errorParams, cancellationToken);
                }
            }
            if (barcodes.Count > 0)
                await repository.AddRangeAsync(barcodes, cancellationToken: cancellationToken);

            return barcodes.Select(x => new DropdownResult
            {
                Value = x.ProductBarCodeId.ToString(CultureInfo.InvariantCulture),
                Label = x.BarCode
            }).ToList();
        }

        public async Task DeleteProductBarCodeAsync(int productBarCodeId, CancellationToken cancellationToken)
        {
            ProductBarCode? barcode = await repository.GetQuery<ProductBarCode>().FirstOrDefaultAsync(x => x.ProductBarCodeId == productBarCodeId, cancellationToken);

            if (barcode == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NotFound, cancellationToken);

            await repository.RemoveAsync<ProductBarCode>(barcode!, cancellationToken: cancellationToken);
        }

        public async Task<GetDataForSubstitutionResult> GetDataForSubstitutionAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            List<ProductSearchEFQueryResult> productResult = await GetProductSearchAsync(customerId, string.Empty, new GetProductListQuery
            {
                Libelle = string.Empty,
                BarCode = string.Empty,
                Modele = string.Empty,
                ProductCodeExternal = string.Empty,
                ProductType = null,
                ProductLifeCycle = null,
                ProductCategory = null,
                ProductStock = null,
                NomFournisseur = string.Empty,
                DateDebut = null,
                DateFin = null,
                IsQuickSearch = false
            }, cancellationToken);

            List<ProductSubstitutionResult> productSubstitution = await GetOrderSubstitutionAsync(customerId, productCode, cancellationToken);
            return new GetDataForSubstitutionResult
            {
                AvailableProducts = productResult.OrderByDescending(x => (x.Quantity - x.ReservedQuantity)).Select(x => new DropdownResult
                {
                    Label = $"{x.ProductCode} - {x.ProductName} (stock: {(x.Quantity - x.ReservedQuantity)})",
                    Value = x.ProductCode
                }).ToList(),
                ProductSubstitution = productSubstitution
            };
        }

        public async Task<Result> SubstituteProductAsync(int customerId, SubstituteProductCommand command, CancellationToken cancellationToken)
        {
            List<string> stateCodes = command.OrderType == "0" ? ["10", "116"] : [command.OrderType];

            List<ProductSubstitutionResult> currentOrders = await GetOrderSubstitutionAsync(customerId, command.OldProductCode, cancellationToken);

            if (stateCodes.Count == 1)
                currentOrders = currentOrders.Where(x => x.OrderState == stateCodes[0]).ToList();

            if (command.StartDate != null)
                currentOrders = currentOrders.Where(x => x.OrderDate.Date >= command.StartDate.Value).ToList();

            if (command.EndDate != null)
                currentOrders = currentOrders.Where(x => x.OrderDate.Date < command.EndDate.Value).ToList();

            if (command.IncludeReservation)
                currentOrders = currentOrders.Where(x => x.ReservedQuantity == 0).ToList();

            Product newProduct = await repository.GetQuery<Product>()
                          .FirstAsync(x => x.CustomerId == customerId
                          && x.ProductCode == command.NewProductCode, cancellationToken);

            List<string> currentOrderNumbers = currentOrders.Select(x => x.OrderNumber).ToList();

            List<OrderLine> orderLines = await repository.GetQuery<OrderLine>()
                             .Where(x => x.CustomerId == customerId &&
                             currentOrderNumbers.Contains(x.OrderNumber))
                             .ToListAsync(cancellationToken);

            List<Order> orders = await repository.GetQuery<Order>()
                         .Where(x => x.StateCode == "116" && x.CustomerId == customerId &&
                          currentOrderNumbers.Contains(x.OrderNumber))
                         .ToListAsync(cancellationToken);

            int counterOk = 0;
            int counterKO = 0;
            StringBuilder errorLog = new();

            foreach (ProductSubstitutionResult productSubstitution in currentOrders)
            {
                try
                {
                    OrderLine orderLine = orderLines.First(x => x.CustomerId == customerId
                                    && x.OrderNumber == productSubstitution.OrderNumber && x.ProductCode!.Equals(command.OldProductCode, StringComparison.OrdinalIgnoreCase));

                    OrderLine? orderLineNew = orderLines.Find(x => x.CustomerId == customerId
                                    && x.OrderNumber == productSubstitution.OrderNumber && x.ProductCode!.Equals(command.NewProductCode, StringComparison.OrdinalIgnoreCase));

                    if (orderLineNew != null)
                    {
                        orderLineNew.Quantity = orderLineNew.Quantity + orderLine.Quantity;
                        await repository.UpdateAsync(orderLineNew, false, cancellationToken);
                    }
                    else
                    {
                        OrderLine newLine = new OrderLine
                        {
                            Quantity = orderLine.Quantity,
                            InitialQuantity = orderLine.Quantity ?? 0,
                            OrderId = productSubstitution.OrderId,
                            ProductId = newProduct.ProductId,
                            ProductName = newProduct.ProductName ?? string.Empty,
                            CustomsNomenclature = newProduct.CustomsNomenclature,
                            OriginCountry = newProduct.OriginCountry,
                            CodeTVA = orderLine.CodeTVA,
                            TaxRate = orderLine.TaxRate,
                            UnitPriceHT = orderLine.UnitPriceHT,
                            UnitPriceTTC = orderLine.UnitPriceTTC,
                            SequentialNumber = orderLine.SequentialNumber,
                            OrderNumberMother = productSubstitution.OrderNumberMother,
                            UnitWeight = newProduct.CalculatedWeight 
                        };

                        await repository.AddAsync(newLine, false, cancellationToken);
                    }

                    orderLine.Quantity = 0;
                    orderLine.CurrentQuantity = 0;
                    await repository.UpdateAsync(orderLine, false, cancellationToken);

                    if (productSubstitution.OrderState == "116")
                    {
                        Order? order = orders.Find(x => x.OrderNumber == productSubstitution.OrderNumber);
                        if (order != null)
                        {
                            order.StateCode = "10";
                            await repository.UpdateAsync(order, false, cancellationToken);
                        }
                    }

                    counterOk += 1;

                }
                catch (Exception ex)
                {
                    errorLog.Append($"Commande {productSubstitution.OrderNumber} <br/>");
                    errorLog.Append($"{ex.Message} <br/><br/>");
                    counterKO += 1;
                }
            }
            await repository.SaveChangesAsync(cancellationToken);
            DateTime now = DateTime.Now;
            List<StockMovement> stockMovements = new List<StockMovement>
                {
                    new StockMovement
                    {
                        CustomerId = customerId,
                        Code = command.OldProductCode,
                        Type = 0,
                        Date = now
                    },
                    new StockMovement
                    {
                        CustomerId = customerId,
                        Code = command.NewProductCode,
                        Type = 0,
                        Date = now
                    }
                };

            await repository.AddRangeAsync(stockMovements, cancellationToken: cancellationToken);


            string modifiedOrderMessage = string.Concat($"{counterOk} ", await messageService.GetLocalizedMessageAsync(
                    new MessageResult("SWAPPRODUCT.MODIFIEDORDERS", "modified orders"),
                    cancellationToken
                )
            );

            if (counterKO != 0)
            {
                string errorMessageTemplate = await messageService.GetLocalizedMessageAsync(
                    new MessageResult(
                        "SWAPPRODUCT.ERROR",
                        "{total_errors} change error <br/>Detailed error report sent to {current_user_email}"
                    ),
                    cancellationToken
                );

                string errorMessage = errorMessageTemplate
                    .Replace("{total_errors}", counterKO.ToString(CultureInfo.InvariantCulture), StringComparison.InvariantCulture)
                    .Replace("{current_user_email}", userContext.Email, StringComparison.InvariantCulture);

                modifiedOrderMessage += "<br/>" + errorMessage;

                string mailSubjectTemplate = await messageService.GetLocalizedMessageAsync(
                    new MessageResult(
                        "SWAPPRODUCT.ERROR.MAIL.SUBJECT",
                        "SwapProduct Error Report {old_product_code}/{new_product_code}"
                    ),
                    cancellationToken
                );

                string mailSubject = mailSubjectTemplate
                    .Replace("{old_product_code}", command.OldProductCode, StringComparison.InvariantCulture)
                    .Replace("{new_product_code}", command.NewProductCode, StringComparison.InvariantCulture);

                await mailService.SendEmailAsync(new MailRequest
                {
                    Subject = mailSubject,
                    Body = errorLog.ToString(),
                    ToEmails = [userContext.Email],
                });
            }

            return Result.Success(message: modifiedOrderMessage);
        }

        public async Task<List<ProductLineResult>> GetProductLinesAsync(string productAnyCode, CancellationToken ctx)
        {
            int customerId = userContext.CustomerId;
            string productCode = await toolService.GetProductCodeAsync(customerId, productAnyCode, ctx);

            List<ProductLineResult> productLines = await repository.GetQuery<Product>()
                            .Where(x => x.CustomerId == customerId &&
                                (
                                    (x.ProductCode != null && x.ProductCode.Contains(productCode)) ||
                                    (x.BarCode != null && x.BarCode.Contains(productCode)) ||
                                    (x.ExternalCode != null && x.ExternalCode.Contains(productCode)) ||
                                    (x.ProductName != null && x.ProductName.Contains(productCode))
                                ))
                            .Select(x => new ProductLineResult
                            {
                                Code = x.ProductCode ?? string.Empty,
                                Label = x.ProductName ?? string.Empty,
                                Price = x.UnitPriceIncludingTva ?? 0
                            })
                            .ToListAsync(ctx);

            return productLines;
        }

        public async Task<OrderLineResult?> GetProductByCodeAsync(string productCode, CancellationToken ctx)
        {
            int customerId = userContext.CustomerId;
            OrderLineResult? product = await repository.GetQuery<Product>()
                          .Where(x => x.CustomerId == customerId && x.ProductCode == productCode)
                          .Select(x => new OrderLineResult
                          {
                              Code = x.ProductCode ?? string.Empty,
                              Label = x.ProductName ?? string.Empty,
                              Price = x.UnitPriceIncludingTva != null ? Convert.ToDecimal(x.UnitPriceIncludingTva, CultureInfo.InvariantCulture) : 0,
                              CodeTVA = x.TvaCode
                          }).FirstOrDefaultAsync(ctx);

            return product;
        }

        public async Task<List<Product>> GetProductsByCodesAsync(int customerId,IReadOnlyList<string> productCodes,CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Product>()
                            .AsNoTracking()
                            .Where(r => r.CustomerId == customerId && productCodes.Contains(r.ProductCode!))
                            .ToListAsync(cancellationToken);
        }

        public async Task UpdateProductReceiptQuantityAsync(int customerId, string productCode, int quantity, CancellationToken cancellationToken)
        {
            int adjustedQuantity = quantity < 0 ? quantity : 0;

            await repository
                .GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == productCode)
                .ExecuteUpdateAsync(
                    updates => updates
                        .SetProperty(
                            p => p.ReceiptQuantity,
                            p => (p.ReceiptQuantity > 0 ? p.ReceiptQuantity : 0) + adjustedQuantity),
                    cancellationToken);
        }
        
        //Private Methods

        private async Task GetAndUpdateProductBarcodeInternalAsync(string inputCode, string currentProductCode, Error errorKey, int customerId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(inputCode)) return;

            string originalCode = await toolService.GetProductCodeAsync(customerId, inputCode, cancellationToken);
            if (!string.IsNullOrEmpty(originalCode) && originalCode != currentProductCode)
            {
                string internalCode = await GetProductCodeByBarCodeInternalAsync(customerId, inputCode, cancellationToken);

                if (!string.IsNullOrEmpty(internalCode))
                {
                    await UpdateProductBarcodeInternalAsync(customerId, internalCode, string.Empty, cancellationToken);
                }
                else
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(errorKey, cancellationToken);
                }
            }
        }

        private async Task ManageProductLotAsync(int customerId, ProductResult productResult, ProductResult originalProductEntity, CancellationToken cancellationToken)
        {
            if (!productResult.ProductCustomerHaveLot.HasValue)
            {
                productResult.HaveLot = originalProductEntity.HaveLot;
            }

            if (productResult.HaveLot && !originalProductEntity.HaveLot)
            {
                List<OrderingGroup> orderingGroups = await GetCurrentOrderingGroupsWithoutProductLotAsync(customerId, productResult.ProductCode, cancellationToken);
                if (orderingGroups.Count > 0)
                {
                    productResult.HaveLot = originalProductEntity.HaveLot;
                }
                else
                {
                    productResult.ForceLotManagementUpdate = true;
                }
            }

            if (!productResult.HaveLot && originalProductEntity.HaveLot)
            {
                bool hasLot = await HasProductsLotAsync(customerId, productResult.ProductCode, cancellationToken);
                if (hasLot)
                {
                    productResult.HaveLot = originalProductEntity.HaveLot;
                }
                else
                {
                    productResult.ForceLotManagementUpdate = true;
                }
            }
        }

        private async Task<List<OrderingGroup>> GetCurrentOrderingGroupsWithoutProductLotAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            List<OrderingGroup> orderingGroups = await repository.GetQuery<OrderingGroup>()
                .Where(og => og.CustomerId == customerId && og.ProductCode == productCode &&
                    (og.QuantityPicking > 0 || og.QuantityReserve > 0 || og.QuantityRebut > 0 || og.QuantityTransfert > 0))
                .Select(og => new OrderingGroup
                {
                    OrderingGroupId = og.OrderingGroupId,
                    GroupNumber = og.GroupNumber
                })
                .ToListAsync(cancellationToken);

            return orderingGroups;
        }

        private async Task<bool> HasProductsLotAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            bool products = await repository.GetSqlQuery<Product>(OrderQueries.SQL_HAS_PRODUCTS_LOT_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("ProductCode", productCode)).AnyAsync(cancellationToken);
            return products;
        }

        private async Task UpdateProductBarcodeInternalAsync(int customerId, string productCode, string barCodeInternal, CancellationToken cancellationToken = default)
        {
            Product? product = await repository.GetQuery<Product>()
                .FirstOrDefaultAsync(p => p.CustomerId == customerId && p.ProductCode == productCode, cancellationToken);

            if (product == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductNotFound, cancellationToken);

            product!.BarCodeInternal = barCodeInternal;
            await repository.UpdateAsync(product, cancellationToken: cancellationToken);
        }

        private async Task<string> GetProductCodeByBarCodeInternalAsync(int customerId, string barCodeInternal, CancellationToken cancellationToken = default)
        {
            string? productCode = await repository
                .GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.BarCodeInternal == barCodeInternal)
                .Select(p => p.ProductCode)
                .FirstOrDefaultAsync(cancellationToken);

            return productCode ?? string.Empty;
        }

        private async Task ValidateIdentifiantProductCodeExternal(string identifiant, CancellationToken cancellationToken)
        {
            if (identifiant!.Trim() != identifiant)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SpaceStartEndprohibited, cancellationToken);
            }
            if (!Regex.IsMatch(identifiant, @"^[A-Za-z0-9 \\\\/_\-\.]+$", RegexOptions.IgnoreCase))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SpecialCharacterProhibitted, cancellationToken);
            }
        }
        
        private async Task<List<ProductSubstitutionResult>> GetOrderSubstitutionAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            SqlBuilder builder = ProductQueries.GetOrderSubstitutionSQL(customerId, productCode);
            List<ProductSubstitutionResult> productSubstitutions = await repository.GetSqlQuery<ProductSubstitutionResult>(builder.ToSql(),
                            builder.GetMySqlParams())
                         .ToListAsync(cancellationToken);

            return productSubstitutions;
        }

        private async Task<int> GetProductBesoinAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            SqlBuilder builder = ProductQueries.GetProductBesoinSQL(customerId, productCode);
            GetProductBesoinEFQueryResult? result = await repository.GetSqlQuery<GetProductBesoinEFQueryResult>(builder.ToSql(), builder.GetMySqlParams())
                         .FirstOrDefaultAsync(cancellationToken);

            return result?.Besoin ?? 0;
        }

        private async Task<List<ProductSearchEFQueryResult>> GetProductSearchAsync(int customerId, string productCode, GetProductListQuery query, CancellationToken ctx)
        {
            query.ProductAnyCode = productCode;
            ProductSearchSqlQueryBuilder builder = new ProductSearchSqlQueryBuilder(query, customerId);
            (string sql, List<MySqlParameter> parameters) = builder.Build();

            List<ProductSearchEFQueryResult> results = await repository
            .GetSqlQuery<ProductSearchEFQueryResult>(sql, parameters.ToArray())
            .ToListAsync(ctx);
            return results;
        }

        private async Task CheckProductDangerousFields(ProductResult productResult)
        {
            if (productResult != null && String.IsNullOrEmpty(productResult.DangerousIdentificationNumber) || String.IsNullOrEmpty(productResult.DangerousPackingInstruction)
              || String.IsNullOrEmpty(productResult.DangerousRiskSymbol) || String.IsNullOrEmpty(productResult.DangerousTechnicalName))
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[productCode]", productResult.ProductCode } };

                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.DangerousProductFieldsMissing, errorParams);
            }
        }

        private async Task CheckProductDangerousEQFields(ProductResult productResult)
        {
            if (productResult != null && (!String.IsNullOrEmpty(productResult.DangerousIdentificationNumber) || !String.IsNullOrEmpty(productResult.DangerousPackingInstruction)
              || !String.IsNullOrEmpty(productResult.DangerousRiskSymbol) || !String.IsNullOrEmpty(productResult.DangerousTechnicalName)))
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[productCode]", productResult.ProductCode } };

                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.DangerousProductEQFieldsMustBeEmpty, errorParams);
            }
        }


    }
}