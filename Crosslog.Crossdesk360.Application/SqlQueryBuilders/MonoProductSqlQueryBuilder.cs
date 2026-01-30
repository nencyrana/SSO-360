namespace Crosslog.Crossdesk360.Application.SqlQueryBuilders
{
    public static class MonoProductSqlQueryBuilder
    {
        public const string SQL_ORDER_MONO_PRODUCT_GET =
            @"select 
                burstglobal.OrderNumber,
                burstglobal.CustomerId,
                burstglobal.ProductCode,
                customer.Code CustomerCode,
                burstglobal.BurstGlobalId,
                burstglobal.BurstGlobalGroupId,
                burstglobal.ProcessType,
                p.ProductId,
                coalesce(CustomerParameterSettingRamasseMono.Value,'0') MustScanStockSupportRamasseMono
            from 
                burstglobal 
                inner join `order` on `order`.CustomerId=burstglobal.CustomerId 
                                      and `order`.OrderNumber=burstglobal.OrderNumber 
                inner join customer on burstglobal.CustomerId =  customer.CustomerId
                left join (select CustomerId barcodeCustomerId, ProductId, ProductCode BarcodeProductCode from product) p on burstglobal.CustomerId = p.BarcodeCustomerId 
                                                                                                                             and burstglobal.ProductCode = p.BarcodeProductCode 
                left join ( CustomerParameterSetting CustomerParameterSettingRamasseMono 
                            inner join CustomerParameter CustomerParameterRamasseMono on CustomerParameterSettingRamasseMono.CustomerParameterId = CustomerParameterRamasseMono.CustomerParameterId 
                                                                                         and CustomerParameterRamasseMono.Code = 'RAMASSE_MONO') on CustomerParameterSettingRamasseMono.CustomerId = BurstGlobal.CustomerId 
            where 
                burstglobal.WarehouseId=?WarehouseId and 
                (productcode=?ProductCode or 
                barcode=?ProductCode or 
                (p.ProductId, ?ProductCode) in (select ProductId, BarCode from productbarcode) or
                externalcode=?ProductCode or 
                barcodeinternal=?ProductCode) and 
                state=1 and 
                deferredpreparation=0 and 
                doubloon=0 and 
                LockCode=0 {0} 
            order by 
                burstglobal.Priority desc, burstglobalid limit 1";

        public const string SQL_ORDER_PRODUCT_GET =
            @"select 
                Product.ProductCode, 
                Product.MultiPack, 
                Product.SerialNumber, 
                Product.Model, 
                Product.Size, 
                Product.Color, 
                BoxPreparation, 
                ExternalCode, 
                BarCode, 
                BarCodeInternal, 
                CategoryTypeCode, 
                Product.ProductName, 
                Height, 
                Length, 
                Width, 
                PackingTypeCode, 
                CalculatedWeight, 
                OrderLine.Quantity,
                (select concat('§',Group_Concat(productbarcode.BarCode separator '§')) MultiBarCodes from productbarcode where productbarcode.ProductId = Product.ProductId) MultiBarCodes,
                (select concat('§',Group_Concat(concat(productvariant.ProductVariantCode,'<=sep=>', productvariant.Quantity) separator '§')) VariantBarCodes from productvariant where productvariant.CustomerId = product.CustomerId and productvariant.ProductCode = product.productCode) Variants
            from 
                 OrderLine inner join Product on OrderLine.CustomerId=Product.CustomerId and Product.ProductCode=OrderLine.ProductCode 
            where 
                OrderLine.CustomerId=?CustomerId and 
                OrderNumber=?OrderNumber";
    }
}
