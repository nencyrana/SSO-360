using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Infrastructure.Utilities
{
    public static class ProductHelper
    {
        public static ProductNatureType GetProductNatureType(string productNatureCode)
        {
            if (int.TryParse(productNatureCode, out int i) && Enum.IsDefined(typeof(ProductNatureType), i))
            {
                return (ProductNatureType)i;
            }
            else
            {
                return ProductNatureType.NotDefined;
            }
        }

        public static Product MapProductResultToProduct(ProductResult source)
        {
            if (source == null)
                return null;

            return new Product
            {
                ProductId = source.ProductId,
                ProductCode = source.ProductCode,
                ProductCodeSecondary = source.ProductCodeSecondary,
                TvaCode = source.CodeTVA,
                BarCode = source.BarCode ?? string.Empty,
                ProductName = source.ProductName ?? source.ProductCode ?? string.Empty,
                UnitPriceIncludingTva = source.UnitPriceTTC,
                Supplier = source.SupplierName,
                Department = source.Family,
                Family = source.Family,
                SubFamily = source.SubFamily,
                Quantity = source.Quantity,
                ReservedQuantity = source.QuantityReserve,
                Description = source.Comment,
                Weight = source.Weight,
                Type = 'P', // default as in Product model
                AlertThreshold = source.AlertThreshold,
                Nature = !string.IsNullOrEmpty(source.Nature) ? source.Nature[0] : '0',
                WarehouseCode = string.Empty,
                RubbishQuantity = source.QuantityRebut,
                ExternalCode = source.ProductCodeExternal ?? string.Empty,
                ReceiptFlag = '0', // default
                SerialNumberManagement = source.SerialNumber ? 1 : 0,
                PictureUrl = source.PictureUrl ?? string.Empty,
                CalculatedWeight = source.CalculatedWeight,
                Comment = source.Comment,
                UnitPurchasePrice = source.UnitPurchasePrice,
                Volume = 0m, // no direct mapping (or use GasVolume + AlcoholVolume if appropriate)
                Length = source.Length,
                Width = source.Width,
                Height = source.Height,
                AvailabilityTypeCode = 0, // default or assign if known
                ProductLifeCycleCode = source.ProductLifeCycleCode ?? string.Empty,
                WeeeAmount = source.WeeeAmount,
                CategoryTypeCode = int.TryParse(source.CategoryTypeCode, out int catCode) ? catCode : 0,
                GaugeUnit = string.Empty, // no mapping
                LotManaged = source.HaveLot ? 1 : 0,
                BarCodeInternal = source.BarCodeInternal,
                ReceiptQuantity = source.QuantityReceipt,
                ReceiptReserveQuantity = source.QuantityReserveReceipt,
                ReceiptRubbishQuantity = source.QuantityRebutReceipt,
                ReceiptTransfertQuantity = source.QuantityTransfertReceipt,
                ResupplyThreshold = source.ResupplyThreshold,
                PickingQuantity = source.PickingQuantity,
                PackingTypeCode = source.PackageCode,
                ProductCodeInformation = string.Empty, // no mapping
                DefaultLocationType = source.ProductLocationType,
                LastPickingDate = null, // no mapping
                PickingType = 'P',
                ExpiredDay = source.ExpiredDay,
                ProductBillingTypeId = source.ProductBillingTypeId > 0 ? source.ProductBillingTypeId : null,
                MultiPack = source.MultiPack == true ? 1 : 0,
                Model = source.Model,
                Size = source.Size,
                Color = source.Color,
                Reconditioning = source.Reconditioning,
                StockRatio = null,
                SerialNumber = source.SerialNumber ? 1 : 0,
                GasVolume = source.GasVolume,
                AlcoholVolume = source.AlcoholVolume,
                PickingSector = source.PickingSector,
                CustomsNomenclature = source.CustomsNomenclature,
                OriginCountry = source.OriginCountry,
                ProductAssortmentId = source.ProductAssortmentId > 0 ? source.ProductAssortmentId : null,
                PreparationInstruction = source.PreparationInstruction,
                SecurityQuantity = source.SecurityQuantity,
                DangerousIdentificationNumber = source.DangerousIdentificationNumber,
                DangerousRiskSymbol = source.DangerousRiskSymbol,
                DangerousTechnicalName = source.DangerousTechnicalName,
                DangerousPackingInstruction = source.DangerousPackingInstruction,
                ProductSupplierId = source.ProductSupplierId > 0 ? source.ProductSupplierId : null,
                MidFactory = source.MidFactory,
                CustomerId = source.CustomerId,
            };
        }

        public static ProductResult MapProductToProductResult(Product product)
        {
            if (product == null)
            {
                return null;
            }
            ProductResult result = new ProductResult
            {
                ProductId = product.ProductId,
                ProductCode = product.ProductCode ?? string.Empty,
                SubFamily = product.SubFamily ?? string.Empty,
                Quantity = product.Quantity,
                QuantityReserve = product.ReservedQuantity,
                QuantityReceipt = product.ReceiptQuantity,
                QuantityRebut = product.RubbishQuantity,
                SecurityQuantity = product.SecurityQuantity,
                SerialNumber = product.SerialNumberManagement != 0,
                ProductAssortmentId = product.ProductAssortmentId ?? null,
                ProductBillingType = product.ProductBillingTypeId,
                PreparationInstruction = product.PreparationInstruction,
                UnitPriceTTC = product.UnitPriceIncludingTva ?? 0,
                CodeTVA = product.TvaCode,
                TvaRate = null,
                BarCode = product.BarCode ?? string.Empty,
                Color = product.Color ?? string.Empty,
                AlcoholVolume = product.AlcoholVolume,
                GasVolume = product.GasVolume,
                AlertThreshold = product.AlertThreshold,
                Comment = product.Comment ?? string.Empty,
                ExpiredDay = product.ExpiredDay,
                MidFactory = product.MidFactory ?? string.Empty,
                Title = product.ProductName ?? string.Empty,
                ProductType = product.Type.ToString() ?? string.Empty,
                PictureUrl = product.PictureUrl ?? string.Empty,
                Nature = product.Nature.ToString() ?? string.Empty,
                Weight = product.Weight,
                Size = product.Size ?? string.Empty,
                CalculatedWeight = product.CalculatedWeight,
                Family = product.Family,
                CustomsNomenclature = product.CustomsNomenclature,
                OriginCountry = product.OriginCountry,
                WeeeAmount = product.WeeeAmount ?? 0,
                ProductCodeSecondary = product.ProductCodeSecondary ?? string.Empty,
                BarCodeInternal = product.BarCodeInternal ?? string.Empty,
                ProductCodeExternal = product.ExternalCode,
                ProductName = product.ProductName,
                ProductLifeCycleCode = product.ProductLifeCycleCode,
                CategoryTypeCode = product.CategoryTypeCode.ToString(CultureInfo.InvariantCulture),
                UnitPurchasePrice = product.UnitPurchasePrice,
                DangerousIdentificationNumber = product.DangerousIdentificationNumber,
                DangerousRiskSymbol = product.DangerousRiskSymbol,
                DangerousTechnicalName = product.DangerousTechnicalName,
                DangerousPackingInstruction = product.DangerousPackingInstruction,
                SupplierCountryCode = string.Empty,
                SupplierProvinceCode = string.Empty,
                ProductSupplierId = product.ProductSupplierId,
                Reconditioning = product.Reconditioning,
                SupplierCode = string.Empty,
                SupplierName = string.Empty,
                SupplierAddress1 = string.Empty,
                SupplierAddress2 = string.Empty,
                SupplierAddress3 = string.Empty,
                SupplierZipCode = string.Empty,
                SupplierCity = string.Empty,
                MultiPack = product.MultiPack != 0,
                Model = product.Model ?? string.Empty,
                Height = product.Height,
                Width = product.Width,
                Length = product.Length
            };
            return result;

        }
    }
}
