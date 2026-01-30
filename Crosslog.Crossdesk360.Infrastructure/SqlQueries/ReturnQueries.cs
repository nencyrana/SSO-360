using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using MySql.Data.MySqlClient;

namespace Crosslog.Crossdesk360.Infrastructure.SqlQueries
{
    public static class ReturnQueries
    {
        public const string SQL_ORDER_RETURN_GET = @"
                                                     SELECT Orderreturn.OrderReturnId ,Orderreturn.ReturnNumber
            ,Orderreturn.OrderNumber
            ,Orderreturn.OrderReturnMotiveCode as MotiveCode
            ,Orderreturn.State
            ,Orderreturn.CreatedDate
            ,Orderreturn.Comment
            ,Orderreturn.Email as CustomerEmail
            ,orderreturnmotive.Label AS MotiveLabel
            ,orderreturnstate.Label as StateLabel
            ,SaleCode  
            from OrderReturn 
                                                     left JOIN OrderReturnMotive ON OrderReturn.OrderReturnMotiveCode = OrderReturnMotive.Code
                                                     left JOIN OrderReturnState ON OrderReturn.State = OrderReturnState.Code
                                                     left JOIN `order` ON orderreturn.OrderNumber = `order`.OrderNumber and orderreturn.CustomerId= `order`.CustomerId
                                                     WHERE orderreturn.CustomerId=@CustomerId and ReturnNumber=?ReturnNumber
                                                     ";

        //public const string SQL_ORDER_RETURN_RETAIL_WITH_INFORMATION_GET = @"
        //                                                                 SELECT 
        //                                                                     Product.ProductCode Code, 
        //                                                                     Product.BarCode, 
        //                                                                     Product.BarCodeInternal, 
        //                                                                     Product.ExternalCode, 
        //                                                                     Product.ProductName Label, 
        //                                                                     OrderReturnRetail.OrderReturnRetailId, 
        //                                                                     OrderReturnRetail.ProductQuantity InitialQuantity, 
        //                                                                     OrderReturnRetail.ProductQuantityReceipt CurrentQuantity,
        //                                                                     orderreturnretailinformation.QualityCode,
        //                                                                     orderreturnretailinformation.Comment,
        //                                                                     orderreturnproductquality.Label QualityLabel
        //                                                                 FROM 
        //                                                                     OrderReturn
        //                                                                     inner join OrderReturnRetail on OrderReturnRetail.OrderReturnId=OrderReturn.OrderReturnId
        //                                                                     inner join Product on Product.CustomerId = OrderReturn.CustomerId
        //                                                                               and Product.ProductCode = OrderReturnRetail.ProductCode
        //                                                                     left join orderreturnretailinformation on orderreturnretailinformation.orderReturnRetailId = OrderReturnRetail.orderReturnRetailId		
        //                                                                     left JOIN orderreturnproductquality ON orderreturnretailinformation.QualityCode = orderreturnproductquality.Code
        //	                                                                                   and orderreturnproductquality.CustomerId = OrderReturn.CustomerId
        //                                                                 WHERE 
        //                                                                     OrderReturn.CustomerId = @CustomerId
        //                                                                     and OrderReturn.ReturnNumber = @ReturnNumber";


        public const string SQL_ORDER_RETURN_EVENT_GET = @"
                                                         SELECT 
                                                         OrderReturnEvent.OrderReturnId,
                                                         OrderReturnEvent.State,
                                                         OrderReturnEvent.CreatedDate as Date,
                                                         OrderReturnEvent.CreatedLogin as Login, 
                                                         OrderReturnState.Label as StateLabel
                                                         FROM OrderReturnEvent
                                                         inner join OrderReturnState on OrderReturnState.Code=OrderReturnEvent.State
                                                         WHERE OrderReturnEvent.OrderReturnId=@OrderReturnId
                                                         ";

        public const string SQL_CUSTOMER_ORDERS_GET = @"
                                                       select 
	                                                       distinct
	                                                       `order`.CustomerId, 
	                                                       coalesce(`order`.OrderNumber,`orderreturn`.OrderNumber)OrderNumber,
                                                           case when `order`.OrderId is null then 'Non' else 'Oui' end IsExpeditionOrderExists,
                                                           concat('OrderReturnId=',coalesce(`orderreturn`.OrderReturnId,''),';OrderNumber=',coalesce(`order`.OrderNumber,''))KeyField,
                                                            orderreturn.ReturnNumber,
                                                           `order`.OrderDate as Date,     
                                                           deliveryaddress.LastName as CustomerName, 
                                                           deliveryaddress.FirstName as CustomerFirstName,
                                                           deliveryaddress.ZipCode as PostalCode
                                                       from 	
	                                                       deliveryaddress 
                                                           inner join  `order` on deliveryaddress.DeliveryAddressId = `Order`.IndexDelivery
                                                           inner join  orderline on `order`.CustomerId = orderline.CustomerId 
	           						                                            and `order`.OrderNumber = orderline.OrderNumber
	                                                       inner join product on orderline.CustomerId = product.CustomerId						  
	           					                                              and orderline.ProductCode = product.ProductCode  
                                                           inner join orderstate on `order`.StateCode = orderstate.Code
	                                                       left join pack on `order`.CustomerId = pack.CustomerId 
	           				                                              and `order`.OrderNumber = pack.OrderNumber
	                                                       left join orderreturn on `order`.CustomerId = orderreturn.CustomerId 
	           				                                              and `order`.OrderNumber = orderreturn.OrderNumber	
                                                                          and orderreturn.State in (10,20,15)
                                                           left join packreturn on  `order`.CustomerId = packreturn.CustomerId 
          				                                                            and `order`.OrderNumber = packreturn.OrderNumber	
                                                       where 
                                                           orderstate.Code not in ('10', '116', '101', '102', '73', '95') 
                                                           {0}
                                                       order by 
                                                            `order`.OrderId desc limit 100";

        public const string SQL_MIN_ORDER_ID_GET =
                                                    @"select min(OrderId) as Value from `order` where `order`.CustomerId = ?CustomerId and `order`.CreatedDate> (Now() - interval (select value  from globalparameter where Code ='SEARCH_ORDER_RETURN_OLDER_THAN') month)";


        public const string SQL_CUSTOMER_ORDERS_WITH_RETURN_NUMBER_GET = @"
                                                                   select 
	                                                                   distinct
	                                                                   `orderreturn`.CustomerId, 
	                                                                   coalesce(`order`.OrderNumber,`orderreturn`.OrderNumber)OrderNumber, 
                                                                        case when `order`.OrderId is null then 'Non' else 'Oui' end IsExpeditionOrderExists,
                                                                        concat('OrderReturnId=',coalesce(`orderreturn`.OrderReturnId,''),';OrderNumber=',coalesce(`order`.OrderNumber,''))KeyField,
	                                                                   `orderreturn`.ReturnNumber, 
                                                                       `order`.OrderDate as Date,    
                                                                       deliveryaddress.LastName as CustomerName, 
                                                                       deliveryaddress.FirstName as CustomerFirstName,
                                                                       deliveryaddress.ZipCode as PostalCode
                                                                   from 	
                                                                        orderreturn
                                                                        left join  `order` on `order`.CustomerId = orderreturn.CustomerId 
	           				                                                                and `order`.OrderNumber = orderreturn.OrderNumber
	                                                                    left join deliveryaddress on deliveryaddress.DeliveryAddressId = `Order`.IndexDelivery
                                                                        left join  orderline on `order`.CustomerId = orderline.CustomerId 
	           						                                                            and `order`.OrderNumber = orderline.OrderNumber
	                                                                    left join product on orderline.CustomerId = product.CustomerId						  
	           					                                                      and orderline.ProductCode = product.ProductCode  
                                                                        left join orderstate on `order`.StateCode = orderstate.Code
	                                                                    left join pack on `order`.CustomerId = pack.CustomerId 
	           				                                                                and `order`.OrderNumber = pack.OrderNumber	                 
                                                                   where 
                                                                        orderreturn.CustomerId = @CustomerId
                                                                        and orderreturn.State in (10,15,20)
                                                                        {0}
                                                                   order by `order`.OrderId desc limit 100";

        public const string SQL_CUSTOMER_ORDERS_WITH_TRACKING_NUMBER_GET =
                                                                        @"select 
                                                                           distinct
                                                                           `order`.CustomerId, 
                                                                           `order`.OrderNumber, 
                                                                           `order`.OrderDate as Date,     
                                                                           deliveryaddress.LastName as CustomerName, 
                                                                           deliveryaddress.FirstName as CustomerFirstName,
                                                                           deliveryaddress.ZipCode as PostalCode
                                                                           from 	
                                                                           deliveryaddress 
                                                                           inner join  `order` on deliveryaddress.DeliveryAddressId = `Order`.IndexDelivery
                                                                           inner join  orderline on `order`.CustomerId = orderline.CustomerId 
          						                                                                    and `order`.OrderNumber = orderline.OrderNumber
                                                                           inner join product on orderline.CustomerId = product.CustomerId						  
          					                                                                      and orderline.ProductCode = product.ProductCode  
                                                                           inner join orderstate on `order`.StateCode = orderstate.Code
                                                                           inner join (select CustomerId, OrderNumber from pack where {0}
				                                                                      union 
				                                                                      select CustomerId, OrderNumber from packreturn where {1})pack on `order`.CustomerId = pack.CustomerId 
          				                                                                                                                                    and `order`.OrderNumber = pack.OrderNumber
                                                                           left join orderreturn on `order`.CustomerId = orderreturn.CustomerId 
          				                                                                      and `order`.OrderNumber = orderreturn.OrderNumber		
                                                                           left join packreturn on  `order`.CustomerId = packreturn.CustomerId 
        				                                                                                    and `order`.OrderNumber = packreturn.OrderNumber	
                                                                           where 
                                                                           orderstate.Code not in ('10', '116', '101', '102', '73', '95')
                                                                           order by `order`.OrderId desc limit 100
                                                                            ";

        public const string SQL_ORDER_RETURN_RETAIL_UPDATE =
                                                             @"
                                                            update 
                                                            OrderReturnRetail 
                                                            set ProductQuantityReceipt = ProductQuantityReceipt {0} ?ProductQuantityReceipt 
                                                            where OrderReturnId=?OrderReturnId and ProductCode=?ProductCode;";

        public const string SQL_PRODUCT_QUANTITY_RECEIPT_UPDATE =
                                                                @"update product set ReceiptQuantity=case when ReceiptQuantity>0 then ReceiptQuantity else 0 end+?QuantityPicking, ReceiptReserveQuantity=case when ReceiptReserveQuantity>0 then ReceiptReserveQuantity else 0 end+?QuantityReserve, ReceiptRubbishQuantity=case when ReceiptRubbishQuantity>0 then ReceiptRubbishQuantity else 0 end+?QuantityRebut, ReceiptTransfertQuantity=case when ReceiptTransfertQuantity>0 then ReceiptTransfertQuantity else 0 end+?QuantityTransfert where customerid=?CustomerId and ProductCode=?ProductCode";

        public const string SQL_GET_ORDERING_GROUP =
                                                    "select * from orderinggroup where groupnumber=?GroupNumber and productcode=?ProductCode and customerid=?CustomerId and coalesce(productlotcode, '') = coalesce(?ProductLotCode, '')";

        //public const string SQL_UPDATE_ORDERING_GROUP =
        //                                                "update orderinggroup set QuantityReserved=?QuantityReserved, LocationIdSource=?LocationIdSource, Sector=?Sector, SupplierArrivalRetailId=?SupplierArrivalRetailId, SupplierArrivalRetailDate=?SupplierArrivalRetailDate, quantitypicking=?QuantityPicking, quantityreserve=?QuantityReserve,quantityrebut=?QuantityRebut,quantitytransfert=?QuantityTransfert,barcodeinternal=?BarCodeInternal where orderinggroupid=?OrderingGroupId";

        public const string SQL_PRODUCT_LOT_QUANTITY_RECEIPT_UPDATE =
                                                            "update productlot set ReceiptQuantity = case when ReceiptQuantity>0 then ReceiptQuantity else 0 end + ?ReceiptQuantity, ReceiptReserveQuantity = case when ReceiptReserveQuantity>0 then ReceiptReserveQuantity else 0 end + ?ReceiptReserveQuantity,ReceiptRebutQuantity = ReceiptRebutQuantity + ?ReceiptRebutQuantity,ReceiptTransfertQuantity = case when ReceiptTransfertQuantity>0 then ReceiptTransfertQuantity else 0 end + ?ReceiptTransfertQuantity where ProductLotCode = ?ProductLotCode and ProductCode = ?ProductCode and CustomerId=?CustomerId;";

        public const string SQL_UPDATE_ORDERING_GROUP_BY_ID = @"
                                                                 update orderinggroup 
                                                                 set {0}
                                                                 where orderinggroupid=?OrderingGroupId";

        public const string SQL_COUNTER_GET =
                                            "select Value from counter where code=?Code {0} for update";

        public const string SQL_COUNTER_INCREMENT_GET =
                                            "update counter set value=value+1 where code=?Code {0}; select Value from counter where code=?Code {0}";

        //public const string SQL_INSERT_ORDERING_GROUP =
        //                                    "insert into orderinggroup (groupnumber,customerid,productcode,barcode,barcodeinternal,externalcode,quantitypicking,quantityreserve,quantityrebut,quantitytransfert,productlotcode,ProductVariantCode,CreatedDate,ReceiptTime,ReceiptLogin, EventStock,EventSource,Login,SupplierArrivalRetailId,SupplierArrivalRetailDate,Sector,LocationIdSource,QuantityReserved) values (?GroupNumber,?CustomerId,?ProductCode,?BarCode,?BarCodeInternal,?ExternalCode, ?QuantityPicking, ?QuantityReserve, ?QuantityRebut,?QuantityTransfert, ?ProductLotCode,?ProductVariantCode,?CreatedDate,?ReceiptTime,?ReceiptLogin, ?EventStock,?EventSource,?Login,?SupplierArrivalRetailId,?SupplierArrivalRetailDate,?Sector,?LocationIdSource,?QuantityReserved)";

        public const string SQL_ORDER_IS_ALL_RETURNED_GET =
                                            "select count(*) as Value from `Order` " +
                                            "inner join OrderLine on OrderLine.OrderId=`Order`.OrderId " +
                                            "inner join Product on Product.ProductId=OrderLine.ProductId and type='P' " +
                                            "where `Order`.CustomerId=?CustomerId and `Order`.OrderNumber=?OrderNumber " +
                                            "group by `Order`.OrderNumber " +
                                            "having (sum(OrderLine.CurrentQuantity) <> (sum(OrderLine.ReturnQuantity) + sum(OrderLine.RubbishQuantity)))";


        public const string SQL_GROUPVERIFICATION_EXIST =
                                                "select * from stockverification where CustomerId=?CustomerId and ProductCode=?ProductCode and (state=0 or state=1)";
        
        public const string SQL_RETURNS_FOR_CUSTOMER_GET = @"
            SELECT distinct
            OrderReturn.ReturnNumber,OrderReturn.OrderNumber,OrderReturn.CustomerId,OrderReturnMotive.Label as MotiveLabel,DeliveryAddress.LastName  as CustomerName,
            OrderReturnState.Label AS StateLabel,OrderReturn.Comment,OrderReturn.OrderReturnMotiveCode,OrderReturn.State,OrderReturn.CreatedDate,SaleCode
            FROM OrderReturn  
            left JOIN OrderReturnRetail on OrderReturn.OrderReturnId = OrderReturnRetail.OrderReturnId
            left JOIN DeliveryAddress  on OrderReturn.OrderNumber = DeliveryAddress.OrderNumber AND DeliveryAddress.CustomerId=@CustomerId
            left JOIN OrderReturnMotive ON OrderReturn.OrderReturnMotiveCode = OrderReturnMotive.Code
            inner JOIN OrderReturnState ON OrderReturn.State = OrderReturnState.Code
            LEFT JOIN `order` ON orderreturn.OrderNumber = `order`.OrderNumber and orderreturn.CustomerId= `order`.CustomerId
            WHERE OrderReturn.ReturnNumber <> '' AND OrderReturn.CustomerId=@CustomerId {0}  
            ";
        public static SqlBuilder BuildGetOrderReturnRetailWithInfoSQL(int customerId, string returnNumber)
        {
            return SqlBuilder.From<OrderReturn>()
                             .Join<OrderReturn, OrderReturnRetail>(JoinType.Inner, (or, orr) => or.OrderReturnId == orr.OrderReturnId)
                             .Join<OrderReturnRetail, Product>(JoinType.Inner, (orr, p) => orr.CustomerId == p.CustomerId && p.ProductCode == orr.ProductCode)
                             .Join<OrderReturnRetail, OrderReturnRetailInformation>(JoinType.Left, (orr, orf) => orr.OrderReturnRetailId == orf.OrderReturnRetailId)
                             .JoinRaw(@"left JOIN orderreturnproductquality ON orderreturnretailinformation.QualityCode = orderreturnproductquality.Code
                                               and orderreturnproductquality.CustomerId = OrderReturn.CustomerId")
                             .Where<OrderReturn>(x => x.CustomerId == customerId && x.ReturnNumber == returnNumber)
                             .SelectField<Product>(x => x.ProductCode, "Code")
                             .SelectField<Product>(x => x.BarCode)
                             .SelectField<Product>(x => x.BarCodeInternal)
                             .SelectField<Product>(x => x.ExternalCode)
                             .SelectField<Product>(x => x.ProductName, "Label")
                             .SelectField<OrderReturnRetail>(x => x.OrderReturnRetailId)
                             .SelectField<OrderReturnRetail>(x => x.ProductQuantity, "InitialQuantity")
                             .SelectField<OrderReturnRetail>(x => x.ProductQuantityReceipt, "CurrentQuantity")
                             .SelectField<OrderReturnRetailInformation>(x => x.QualityCode)
                             .SelectField<OrderReturnRetailInformation>(x => x.Comment)
                             .SelectField<OrderReturnProductQuality>(x => x.Label, "QualityLabel");
        }
    }

        public static class OrderReturnSqlBuilder
        {
            private const string SQL_RETURNS_FOR_CUSTOMER_GET = @"
            SELECT DISTINCT
            OrderReturn.ReturnNumber,
            OrderReturn.OrderNumber,
            OrderReturn.CustomerId,
            OrderReturnMotive.Label AS MotiveLabel,
            DeliveryAddress.LastName AS CustomerName,
            OrderReturnState.Label AS StateLabel,
            OrderReturn.Comment,
            OrderReturn.OrderReturnMotiveCode AS MotiveCode,
            OrderReturn.State,
            OrderReturn.CreatedDate,
            SaleCode
        FROM OrderReturn
        LEFT JOIN OrderReturnRetail 
            ON OrderReturn.OrderReturnId = OrderReturnRetail.OrderReturnId
        LEFT JOIN DeliveryAddress  
            ON OrderReturn.OrderNumber = DeliveryAddress.OrderNumber 
            AND DeliveryAddress.CustomerId=@CustomerId
        LEFT JOIN OrderReturnMotive 
            ON OrderReturn.OrderReturnMotiveCode = OrderReturnMotive.Code
        INNER JOIN OrderReturnState 
            ON OrderReturn.State = OrderReturnState.Code
        LEFT JOIN `order` 
            ON OrderReturn.OrderNumber = `order`.OrderNumber 
            AND OrderReturn.CustomerId= `order`.CustomerId
        WHERE OrderReturn.ReturnNumber <> '' 
            AND OrderReturn.CustomerId=@CustomerId
        ";

            public static (string Sql, List<MySqlParameter> Parameters) Build(
                int customerId,
                bool isQuickSearch=false,
                string orderNumber = "",
                string productCode = "",
                string returnCode = "",
                string customerName = "",
                string customerAddress = "",
                string customerZipCode = "",
                string customerCity = "",
                string customerCountry = "",
                string saleCode = "",
                DateTime? startDate = null,
                DateTime? endDate = null)
            {
                var where = new List<string>();
                var ps = new List<MySqlParameter>
            {
                new("@CustomerId", MySqlDbType.Int32) { Value = customerId }
            };

                if (isQuickSearch)
                {
                    if (!string.IsNullOrWhiteSpace(orderNumber))
                    {
                        where.Add("(OrderReturn.OrderNumber LIKE @OrderNumber OR OrderReturn.ReturnNumber LIKE @OrderNumber)");
                        ps.Add(new("@OrderNumber", MySqlDbType.VarChar) { Value = $"%{orderNumber}%" });
                    }
                }
                else
                {
                    if (startDate.HasValue)
                    {
                        where.Add("OrderReturn.CreatedDate >= @StartDate");
                        ps.Add(new("@StartDate", MySqlDbType.DateTime) { Value = startDate.Value });
                    }
                    if (endDate.HasValue)
                    {
                        where.Add("OrderReturn.CreatedDate <= @EndDate");
                        ps.Add(new("@EndDate", MySqlDbType.DateTime) { Value = endDate.Value });
                    }
                    if (!string.IsNullOrWhiteSpace(orderNumber))
                    {
                        where.Add("OrderReturn.OrderNumber = @ExactOrderNumber");
                        ps.Add(new("@ExactOrderNumber", MySqlDbType.VarChar) { Value = orderNumber });
                    }
                    if (!string.IsNullOrWhiteSpace(productCode))
                    {
                        where.Add("OrderReturnRetail.ProductCode = @ProductCode");
                        ps.Add(new("@ProductCode", MySqlDbType.VarChar) { Value = productCode });
                    }
                    if (!string.IsNullOrWhiteSpace(returnCode))
                    {
                        where.Add("OrderReturn.ReturnNumber LIKE @ReturnCode");
                        ps.Add(new("@ReturnCode", MySqlDbType.VarChar) { Value = returnCode });
                    }
                    if (!string.IsNullOrWhiteSpace(customerName))
                    {
                        where.Add("LastName LIKE @CustomerName");
                        ps.Add(new("@CustomerName", MySqlDbType.VarChar) { Value = $"%{customerName}%" });
                    }
                    if (!string.IsNullOrWhiteSpace(customerAddress))
                    {
                        where.Add("Address1 = @CustomerAddress");
                        ps.Add(new("@CustomerAddress", MySqlDbType.VarChar) { Value = customerAddress });
                    }
                    if (!string.IsNullOrWhiteSpace(customerZipCode))
                    {
                        where.Add("ZipCode = @ZipCode");
                        ps.Add(new("@ZipCode", MySqlDbType.VarChar) { Value = customerZipCode });
                    }
                    if (!string.IsNullOrWhiteSpace(customerCity))
                    {
                        where.Add("City = @CustomerCity");
                        ps.Add(new("@CustomerCity", MySqlDbType.VarChar) { Value = customerCity });
                    }
                    if (!string.IsNullOrWhiteSpace(customerCountry))
                    {
                        where.Add("Country = @CustomerCountry");
                        ps.Add(new("@CustomerCountry", MySqlDbType.VarChar) { Value = customerCountry });
                    }
                    if (!string.IsNullOrWhiteSpace(saleCode))
                    {
                        where.Add("SaleCode = @SaleCode");
                        ps.Add(new("@SaleCode", MySqlDbType.VarChar) { Value = saleCode });
                    }
                }

                var finalSql = SQL_RETURNS_FOR_CUSTOMER_GET;
                if (where.Count > 0)
                    finalSql += " AND " + string.Join(" AND ", where);

                return (finalSql, ps);
            }
        }
}
