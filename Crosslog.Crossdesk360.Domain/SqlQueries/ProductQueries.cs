using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public static class ProductQueries
    {
        public const string SQL_ORDER_FOR_PRODUCT_GET = @"
        SELECT 
    orderstate.Label AS OrderState, 
    CONCAT(LastName,' ',FirstName) AS CustomerName, 
    ItemPrice, 
    orderline.Quantity,
    orderline.OrderNumber,
    OrderDate 
FROM 
    (SELECT 
         orderline.CustomerId,
         orderline.OrderNumber,
         orderline.UnitPriceTTC AS ItemPrice,
         orderline.Quantity
     FROM 
         product 
         INNER JOIN orderline ON orderline.ProductId = product.ProductId
     WHERE 
         product.CustomerId = @CustomerId 
         AND product.ProductCode = @ProductCode 
     ORDER BY 
         orderline.OrderLineId DESC 
     LIMIT 20000
    ) AS orderline 
    INNER JOIN `order` ON `order`.OrderNumber = orderline.OrderNumber 
                        AND `order`.CustomerId = orderline.CustomerId 
    INNER JOIN deliveryaddress ON deliveryaddress.DeliveryAddressId = `order`.IndexDelivery
    LEFT JOIN globalcustomer.orderstate ON orderstate.Code = `order`.StateCode
";


        public static SqlBuilder GetMovementForExportSQL(int customerId,
            string? productCode,
            DateTime startDate,
            DateTime endDate)
        {
            var sqlBuilder = SqlBuilder.FromRaw("stockevent")
                             .JoinRaw(@"inner join stockeventstate on stockevent.MovementCode = stockeventstate.Code 
                                INNER JOIN product ON stockevent.CustomerId = product.CustomerId AND stockevent.ProductCode = product.ProductCode")
                             .WhereRaw("stockevent.CustomerId = @CustomerId")
                             .SelectRaw("stockevent.ProductCode,product.ProductName,stockeventstate.Label as Titre,Operation,QuantityMovement,QuantityStock, Date,stockevent.Comment, stockevent.MovementId")
                             .OrderBy("Date DESC");

            sqlBuilder.AddParameter("CustomerId", customerId);

            if (!string.IsNullOrEmpty(productCode))
            {
                sqlBuilder.AddParameter("ProductCode", productCode);
                sqlBuilder.WhereRaw("stockevent.ProductCode = @ProductCode");
            }

            sqlBuilder.AddParameter("StartDate", startDate);
            sqlBuilder.AddParameter("EndDate", endDate);
            sqlBuilder.WhereRaw("stockevent.Date >= @StartDate AND stockevent.Date <= @EndDate");

            return sqlBuilder;
        }

        public static SqlBuilder GetStockMovemnetSQL(int customerId, string productCode)
        {
            var builder = SqlBuilder.FromRaw("")
                          .JoinRaw("stockevent use index (idx_stockevent_ProductCode_CustomerId_Date) straight_join stockeventstate on stockevent.MovementCode = stockeventstate.Code")
                          .WhereRaw(@"CustomerId = @CustomerId AND 
                                    ProductCode = @ProductCode AND 	
                                    Date > '1950-01-01'")
                          .SelectRaw(@"Date as MovementDate,
                                        Label as Title,
                                        Operation,
                                        Login,
                                        QuantityStock,
                                        QuantityMovement as Quantity,
                                        Comment,
                                        StockEventId as EventId,
                                        MovementId as Origine,
                                        LocationNumber,
                                        LocationNumberTarget")
                          .OrderBy("Date DESC")
                          .Limit(10000);

            builder.AddParameter("CustomerId", customerId);
            builder.AddParameter("ProductCode", productCode);

            return builder;
        }

        public static SqlBuilder GetOrdersPickingSQL(int customerId,
            string burstId,
            string locationCode,
            string productCode)
        {
            var builder = SqlBuilder.FromRaw("burstretail")
                          .JoinRaw(@"INNER JOIN location ON location.LocationId= burstretail.LocationId 
                            INNER JOIN `order` ON `order`.OrderNumber= burstretail.OrderNumber and `order`.CustomerId= burstretail.CustomerId
                            INNER JOIN orderstate ON orderstate.Code= `order`.StateCode")
                          .WhereRaw(@"BurstId=@BurstId 
                            AND location.Code=@LocationCode 
                            AND burstretail.ProductCode=@ProductCode 
                            AND burstretail.CustomerId=@CustomerId;")
                          .SelectRaw("`order`.OrderNumber AS Value, CONCAT(StateCode,' - ', Label) AS Label");

            builder.AddParameter("BurstId", burstId);
            builder.AddParameter("ProductCode", productCode);
            builder.AddParameter("CustomerId", customerId);
            builder.AddParameter("LocationCode", locationCode);

            return builder;
        }

        public static SqlBuilder GetProductStatisticsSQL(int customerId, string productCode)
        {
            var builder = SqlBuilder.FromRaw("stockevent")
                          .JoinRaw("inner join stockeventstate on stockevent.MovementCode = stockeventstate.Code")
                          .WhereRaw(@"CustomerId = @CustomerId 
                                    AND ProductCode = @ProductCode 
                                    and Operation is not null")
                          .SelectRaw(@"SUM(QuantityMovement) as Total, 
                                    stockeventstate.Label as OperationLabel, 
                                    stockeventstate.Operation as OperationType")
                          .GroupBy("stockeventstate.StockEventStateId");

            builder.AddParameter("CustomerId", customerId);
            builder.AddParameter("ProductCode", productCode);

            return builder;
        }

        public static SqlBuilder GetProductLotsSQL(int customerId, string productCode)
        {
            var builder = SqlBuilder.FromRaw("location")
                          .JoinRaw(@"inner join productlot on productlot.ProductLotId = location.ProductLotId")
                          .WhereRaw(@"location.CustomerId =  @CustomerId AND location.ProductCode =  @ProductCode AND location.Type <> 'R'")
                          .SelectRaw("productlotcode as ProductLotCode, ExpiredDate as ExpirationDate, Sum(Quantity) as LeftQuantity")
                          .GroupBy("productlotcode");

            builder.AddParameter("CustomerId", customerId);
            builder.AddParameter("ProductCode", productCode);

            return builder;
        }

        public static SqlBuilder GetProductBarCodesSQL(int customerId, string productCode)
        {
            var builder = SqlBuilder.FromRaw("productbarcode")
                          .JoinRaw(@"inner join product on productbarcode.ProductId = product.ProductId")
                          .WhereRaw(@"product.CustomerId = @CustomerId and product.ProductCode = @ProductCode")
                          .SelectRaw("CAST(productbarcode.ProductBarCodeId AS CHAR )as Value,productbarcode.BarCode as Label");

            builder.AddParameter("CustomerId", customerId);
            builder.AddParameter("ProductCode", productCode);

            return builder;
        }

        public static SqlBuilder GetProductBesoinSQL(int customerId, string productCode)
        {
            var builder = SqlBuilder.FromRaw("orderline")
                          .JoinRaw(@"inner join `order`  on `order`.OrderNumber=orderline.OrderNumber AND `order`.customerid = orderline.customerid")
                          .JoinRaw(@"inner join product   on product.ProductCode = orderline.ProductCode AND product.customerid = orderline.CustomerId")
                          .WhereRaw(@"(orderline.Quantity-orderline.CurrentQuantity>(product.Quantity-product.ReservedQuantity)) and `order`.StateCode='10' AND orderline.CustomerId = @CustomerId AND orderline.ProductCode = @ProductCode ")
                          .SelectRaw("orderline.ProductCode, SUM(orderline.Quantity-orderline.CurrentQuantity-(product.Quantity-product.ReservedQuantity)) AS Besoin")
                          .GroupBy("orderline.ProductCode");

            builder.AddParameter("CustomerId", customerId);
            builder.AddParameter("ProductCode", productCode);

            return builder;
        }
        public static SqlBuilder GetOrderSubstitutionSQL(int customerId, string productCode)
        {
            var builder = SqlBuilder.From<Order>()
                          .Join<Order, OrderLine>(JoinType.Inner, (o, ol) => o.OrderNumber == ol.OrderNumber && o.CustomerId == ol.CustomerId)
                          .Where<Order>(o => o.CustomerId == customerId && new[] { "10", "116" }.Contains(o.StateCode))
                          .Where<OrderLine>(ol => ol.ProductCode == productCode)
                          .SelectRaw("orderline.ProductCode,`order`.OrderId,`order`.OrderNumberMother ,`order`.OrderNumber,StateCode AS OrderState,orderline.Quantity,CurrentQuantity AS ReservedQuantity,`order`.OrderDate");

            return builder;
        }
    }
}
