using Crosslog.Crossdesk360.Domain.Helpers;

namespace Crosslog.Crossdesk360.Application.SqlQueryBuilders
{
    public static class PrelevementProductSqlQueryBuilder
    {
        public static SqlBuilder SQL_BURST_MODEL_GET(int burstId)
        {
            var builder = SqlBuilder
                .FromRaw("BurstModel")
                .JoinRaw(@"INNER JOIN BurstRetail
                    ON BurstRetail.BurstModelId = BurstModel.BurstModelId")
                .SelectRaw(@"
                    BurstModel.BurstModelId,
                    BurstModel.Model,
                    count(*) as LocationCount,
                    sum(BurstRetail.Quantity - BurstRetail.PickedQuantity) as Quantity,
                    BurstModel.Login")
                .WhereRaw("BurstModel.BurstId = @BurstId")
                .WhereRaw("BurstRetail.Quantity - BurstRetail.PickedQuantity > 0")
                .GroupBy(@"BurstModel.BurstModelId,
                    BurstModel.Model");

            builder.AddParameter("BurstId", burstId);
            return builder;
        }

        public static SqlBuilder SQL_BURST_MODEL_RETAIL_GET()
        {
            return SqlBuilder
                .FromRaw("burstretail")
                .JoinRaw("INNER JOIN location ON burstretail.LocationId = location.LocationId")
                .JoinRaw("INNER JOIN zone ON zone.ZoneId = location.ZoneId")
                .JoinRaw("INNER JOIN product ON product.CustomerId = burstretail.CustomerId AND product.ProductCode = burstretail.ProductCode")
                .SelectRaw(@"
                    product.ProductCode,
                    product.BarCode,
                    product.BarCodeInternal,
                    product.ExternalCode,
                    product.ProductName,
                    zone.Label AS Zone,
                    location.Sector,
                    location.Code AS Location,
                    burstretail.Quantity,
                    burstretail.PickedQuantity,
                    burstretail.BurstId,
                    burstretail.OrderNumber
                ");
        }

        public const string SQL_BURST_RETAIL_INSERT =
            @"SET SESSION TRANSACTION ISOLATION LEVEL READ COMMITTED;   
            insert into 
	            burstretail (BurstRetailId, BurstId, ProductCode, LocationId, Quantity, OrderNumber, CustomerId, BurstModelId, PickingBlocked)
            select
	            existingburstretail.BurstRetailId, @BurstId, @ProductCode, @LocationId, @Quantity , @OrderNumber, @CustomerId, @BurstModelId, @PickingBlocked
            from
	            (select 1)minimum
                left join (select 
					            * 
			               from 
					            burstretail existingburstretail 
			               where 
					            existingburstretail.BurstId = @BurstId
					            and existingburstretail.OrderNumber = @OrderNumber
					            and existingburstretail.CustomerId = @CustomerId
					            and existingburstretail.ProductCode = @ProductCode
					            and existingburstretail.LocationId = @LocationId limit 1) existingburstretail on existingburstretail.BurstId = @BurstId
            on duplicate key update burstretail.Quantity = @Quantity + existingburstretail.Quantity;
            SET SESSION TRANSACTION ISOLATION LEVEL REPEATABLE READ";
    }
}
