using Crosslog.Crossdesk360.Domain.Helpers;

namespace Crosslog.Crossdesk360.Application.SqlQueryBuilders
{
    public static class PrelevementSqlQueryBuilder
    {
        public static SqlBuilder SQL_GET_PICKING_INFO(int burstId)
        {
            var builder = SqlBuilder
                .FromRaw("BurstRetail")
                .JoinRaw(@"INNER JOIN Product 
                      ON Product.CustomerId = BurstRetail.CustomerId 
                      AND Product.ProductCode = BurstRetail.ProductCode")
                .JoinRaw(@"INNER JOIN Location 
                      ON BurstRetail.LocationId = Location.LocationId")
                .JoinRaw(@"LEFT JOIN ProductVariant 
                      ON ProductVariant.ProductVariantId = Location.ProductVariantId")
                .JoinRaw(@"LEFT JOIN (CustomerParameterSetting 
                      INNER JOIN CustomerParameter 
                        ON CustomerParameterSetting.CustomerParameterId = CustomerParameter.CustomerParameterId 
                        AND CustomerParameter.Code = 'ShowProductNameOnPreparing') 
                      ON CustomerParameterSetting.CustomerId = BurstRetail.CustomerId")
                .SelectRaw(@"BurstRetail.ProductCode,
                     Product.ProductName,
                     CASE WHEN COALESCE(TRIM(Product.Size), '') <> '' THEN 'Taille' ELSE 'Nom du Produit' END AS DetailLabel,
                     CASE WHEN COALESCE(TRIM(Product.Size), '') <> '' THEN Product.Size ELSE Product.ProductName END AS DetailValue,
                     CustomerParameterSetting.Value AS ShowProductNameOnPreparing,
                     BurstRetail.PickingBlocked,
                     Product.ExternalCode,
                     Product.BarCode,
                     Product.BarCodeInternal,
                     ProductVariant.Label AS ProductVariantLabel,
                     ProductVariant.Quantity AS ProductVariantQuantity,
                     Product.LotManaged,
                     Product.SerialNumberManagement,
                     Product.PreparationInstruction,
                     Location.LocationId,
                     CONVERT(Location.ZoneId, CHAR(100)) AS Zone,
                     Location.Sector,
                     Location.Code AS Location,
                     CAST(Location.PickingOrder AS CHAR) AS PickingOrder")
                .WhereRaw("BurstRetail.LocationId IS NOT NULL")
                .WhereRaw("BurstRetail.BurstId = @BurstId")
                .WhereRaw("Location.Type <> 'R'")
                .WhereRaw("(BurstRetail.Quantity - BurstRetail.PickedQuantity) > 0")
                .GroupBy(@"BurstRetail.ProductCode,
                      BurstRetail.PickingBlocked,
                      Product.ExternalCode,
                      Product.BarCode,
                      Product.BarCodeInternal,
                      ProductVariant.Label,
                      ProductVariant.Quantity,
                      Product.LotManaged,
                      Product.SerialNumberManagement,
                      Product.PreparationInstruction,
                      Location.LocationId,
                      Location.ZoneId,
                      Location.Sector,
                      Location.Code,
                      Location.PickingOrder,
                      CustomerParameterSetting.Value");

            builder.AddParameter("BurstId", burstId);
            return builder;
        }

        public static SqlBuilder SQL_GET_PICKING_INFO_UPDATED(int burstId)
        {
            var builder = SqlBuilder
                .FromRaw("BurstRetail")
                .JoinRaw(@"INNER JOIN Location 
                      ON Location.LocationId = BurstRetail.LocationId")
                .JoinRaw(@"INNER JOIN Product 
                      ON BurstRetail.CustomerId = Product.CustomerId 
                      AND BurstRetail.ProductCode = Product.ProductCode")
                .JoinRaw(@"LEFT JOIN (CustomerParameterSetting 
                      INNER JOIN CustomerParameter 
                        ON CustomerParameterSetting.CustomerParameterId = CustomerParameter.CustomerParameterId 
                        AND CustomerParameter.Code = 'ShowProductNameOnPreparing') 
                      ON CustomerParameterSetting.CustomerId = BurstRetail.CustomerId")
                .SelectRaw(@"BurstRetail.ProductCode,
                     Product.ProductName,
                     CASE WHEN COALESCE(TRIM(Product.Size), '') <> '' THEN 'Taille' ELSE 'Nom du Produit' END AS DetailLabel,
                     CASE WHEN COALESCE(TRIM(Product.Size), '') <> '' THEN Product.Size ELSE Product.ProductName END AS DetailValue,
                     BurstRetail.PickingBlocked,
                     CustomerParameterSetting.Value AS ShowProductNameOnPreparing,
                     Location.LocationId,
                     Location.Code AS Location,
                     SUM(BurstRetail.Quantity) AS Quantity,
                     SUM(BurstRetail.Quantity - BurstRetail.PickedQuantity) AS CurrentQuantity")
                .WhereRaw("BurstRetail.LocationId IS NOT NULL")
                .WhereRaw("BurstRetail.BurstId = @BurstId")
                .WhereRaw("(BurstRetail.Quantity - BurstRetail.PickedQuantity) > 0")
                .GroupBy(@"BurstRetail.ProductCode,
                      Location.LocationId,
                      Location.Code,
                      BurstRetail.PickingBlocked,
                      CustomerParameterSetting.Value");

            builder.AddParameter("BurstId", burstId);

            return builder;
        }

    }
}
