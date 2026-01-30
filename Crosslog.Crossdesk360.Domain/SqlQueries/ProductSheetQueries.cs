using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public static class ProductSheetQueries
    {
        public const string SQL_LOCATION_HISTORY_GET =
            "select Location.Code, Location.Type from StockEvent " +
            "inner join Customer on Customer.CustomerId = StockEvent.CustomerId " +
            "inner join Location on Location.WarehouseId=Customer.WarehouseId and Location.Code = StockEvent.LocationNumber " +
            "where StockEvent.CustomerId=?CustomerId and StockEvent.ProductCode=?ProductCode " +
            "group by Location.Code order by StockEvent.Date desc";
        public const string SQL_VERIFICATION_RETAIL_GET =
           "select GroupNumber,CreatedDate,stockverification.CustomerId,barcode,barcodeinternal,externalcode,stockverification.productcode,StockVerificationId,stockverification.quantity,stockverification.quantityreal,location.Code AS Location,stockverification.type,login,stockverification.locationid from stockverification " +
           "left join location on location.locationid=stockverification.locationid " +
           "where groupnumber=?GroupNumber";
        public const string SQL_PRODUCT_TOTAL_QUANTITY_RESERVED_GET =
            "select COALESCE(SUM(CurrentQuantity), 0) AS Value from OrderLine " +
            "inner join `Order` on `Order`.CustomerId=OrderLine.CustomerId and `Order`.OrderNumber=OrderLine.OrderNumber " +
            "where OrderLine.CustomerId=?CustomerId and (StateCode='10' or StateCode='116' or (StateCode='101' and PickingDate is null)) and ProductCode=?ProductCode";
        public const string SQL_ORDER_QUANTITY_RESERVED_NOT_COMPLETED_GET =
            "select `Order`.OrderNumber, CurrentQuantity from OrderLine " +
            "inner join `Order` on `Order`.CustomerId=OrderLine.CustomerId and `Order`.OrderNumber=OrderLine.OrderNumber " +
            "where OrderLine.CustomerId=?CustomerId and StateCode='10' and ProductCode=?ProductCode and CurrentQuantity > 0 order by OrderDate desc";
        public const string SQL_ORDER_QUANTITY_RESERVED_COMPLETED_GET =
           "select `Order`.OrderNumber, CurrentQuantity from OrderLine " +
           "inner join `Order` on `Order`.CustomerId=OrderLine.CustomerId and `Order`.OrderNumber=OrderLine.OrderNumber " +
           "where OrderLine.CustomerId=?CustomerId and StateCode='116' and ProductCode=?ProductCode and CurrentQuantity > 0 order by OrderDate desc";
        public const string SQL_ORDER_QUANTITY_RESERVED_COMPLETED_ANOMALIE_GET =
            "select `Order`.OrderNumber, CurrentQuantity from OrderLine " +
            "inner join `Order` on `Order`.CustomerId=OrderLine.CustomerId and `Order`.OrderNumber=OrderLine.OrderNumber " +
            "where OrderLine.CustomerId=?CustomerId and StateCode='116' and ProductCode=?ProductCode and CurrentQuantity <> Quantity  order by OrderDate desc";
        public const string SQL_ORDER_QUANTITY_RESERVED_BURST_GET =
           "select `Order`.OrderNumber, CurrentQuantity from OrderLine " +
           "inner join `Order` on `Order`.CustomerId=OrderLine.CustomerId and `Order`.OrderNumber=OrderLine.OrderNumber " +
           "where OrderLine.CustomerId=?CustomerId and StateCode='101' and ProductCode=?ProductCode and CurrentQuantity > 0 and PickingDate is null order by OrderDate desc";

    }
}
