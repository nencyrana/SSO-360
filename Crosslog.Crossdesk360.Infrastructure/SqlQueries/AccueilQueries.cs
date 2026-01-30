using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Infrastructure.SqlQueries
{
    public class AccueilQueries
    {
      public const string SQL_ORDERS_FOR_STATE_FOR_DAY_GET = @"
            SELECT `order`.OrderNumber, OrderDate, TotalOrder as Total,Country, carrier.Name AS CarrierName,deliveryaddress.LastName AS ClientName, orderstatelabel.Label as StateCode FROM event 
            INNER JOIN `order` ON event.CustomerId = `order`.CustomerId AND event.OrderNumber = `order`.OrderNumber 
            INNER JOIN carrier   ON `order`.CarrierCode  = carrier.CarrierCode 
            INNER JOIN OrderState   ON `order`.StateCode  = OrderState.Code 
            LEFT JOIN orderstatelabel ON orderstate.OrderStateId = orderstatelabel.OrderStateId AND orderstatelabel.LanguageId = {1}
            INNER JOIN deliveryaddress ON deliveryaddress.CustomerId = `order`.CustomerId AND deliveryaddress.OrderNumber = `order`.OrderNumber
            WHERE event.CustomerId=@CustomerId {0} AND event.Date = @StartDate 
            GROUP BY `order`.OrderNumber, OrderDate, TotalOrder,Country
            ORDER BY TotalOrder desc 
            ";
      public const string SQL_PRODUCTS_DETAIL_GET = @"
            SELECT product.ProductCode as Code, ProductName as Label, SUM(QuantityMovement) as Quantity, (UnitPriceIncludingTva *  SUM(QuantityMovement)) as Cost FROM stockevent 
            INNER JOIN product ON stockevent.CustomerId = product.CustomerId AND stockevent.ProductCode = product.ProductCode
            WHERE stockevent.CustomerId=@CustomerId and MovementCode=@StateCode AND StockEventId >= @StockEventId and Date = @StartDate 
            GROUP BY product.ProductCode, ProductName 
            ";
      public const string SQL_CLAIM_FOR_MOVEMENTCODE_GET = @"
            SELECT claim.ClaimId, claim.Comment, CONVERT(claim.CreatedDate, DATE) AS StateDate, claimstateorder.Label  FROM claimevent 
            INNER JOIN claimstate ON claimstate.Code=claimevent.StateCode
            INNER JOIN claim ON claimevent.ClaimId = claim.ClaimId
            INNER JOIN claimstate claimstateorder ON claimstateorder.Code = claim.StateCode
            WHERE claimevent.CustomerId=@CustomerId and claimstate.TreatmentCode=@TreatmentCode AND EventDate >= @StartDate AND EventDate <= @EndDate 
            ";
      public const string SQL_CF_FOR_STATE_GET = @"
            SELECT supplierorder.OrderNumber,SupplierName, COUNT(*) AS TotalReference, SUM(InitialQuantity) AS TotalQuantity , SUM(CurrentQuantity) AS ReceiptQuantity
            FROM supplierorderevent
            INNER JOIN supplierorder ON supplierorder.CustomerId = supplierorderevent.CustomerId AND supplierorder.OrderNumber = supplierorderevent.OrderNumber
            INNER JOIN supplierorderretail ON supplierorderretail.CustomerId = supplierorderevent.CustomerId AND supplierorderevent.OrderNumber = supplierorderretail.OrderNumber
            WHERE supplierorderevent.CustomerId=@CustomerId {0} AND supplierorderevent.CreatedDate = @StartDate 
            group by supplierorder.OrderNumber,SupplierName
            ";
      public  const string SQL_ORDERS_FOR_STATE_GET = @"
            SELECT `order`.OrderNumber,`order`.OrderDate,`order`.TotalItems AS Total, carrier.Name AS CarrierName,deliveryaddress.LastName AS ClientName
            FROM `order`
            INNER JOIN deliveryaddress  ON deliveryaddress.CustomerId = `order`.CustomerId AND deliveryaddress.OrderNumber = `order`.OrderNumber
            INNER JOIN carrier   ON `order`.CarrierCode  = carrier.CarrierCode 
            WHERE `order`.customerId = @CustomerId AND `order`.StateCode = @StateCode
            ";
      public const string SQL_DASHBOARD_PRODUCT_MISSING_GET = @"
            SELECT Orderline.ProductCode AS Code,Orderline.ProductName AS Label, sum(Orderline.Quantity-CurrentQuantity) AS TotalDecimal FROM Orderline
            INNER join `order` o ON orderline.OrderID = o.OrderId
            INNER JOIN PRoduct ON orderline.ProductId = product.ProductId AND product.Type='P'
            WHERE o.cUstomerID = @CustomerId AND StateCode = '10' AND o.CreatedDate < (now() - INTERVAL 5 MINUTE)
            GROUP BY orderline.ProductCode,orderline.ProductName HAVING TotalDecimal > 0
            ORDER BY TotalDecimal desc
            ";
       public const string SQL_ARRIVAL_ALERT_GET = @"
            SELECT supplierarrivalretail.SupplierArrivalRetailId,supplierarrivalretail.ActionDate,
            (SELECT Message FROM supplierarrivalcommunication WHERE SupplierArrivalRetailId=supplierarrivalretail.SupplierArrivalRetailId ORDER BY SupplierArrivalCommunicationId DESC LIMIT 1) AS Message
            FROM supplierarrival
            INNER JOIN supplierarrivalretail ON supplierarrival.SupplierArrivalId = supplierarrivalretail.SupplierArrivalId
            WHERE customerid=@CustomerId AND supplierarrivalretail.State=1 
            HAVING (SELECT type FROM supplierarrivalcommunication WHERE SupplierArrivalRetailId=supplierarrivalretail.SupplierArrivalRetailId ORDER BY SupplierArrivalCommunicationId DESC LIMIT 1) = 1
            ";
        public const string SQL_STOCK_ENDING_GET = @"
            SELECT ProductCode as Code,(Quantity -ReservedQuantity) as Quantity,ProductName  as Label
            FROM product 
            WHERE CustomerId=@CustomerId AND AlertThreshold > 0 and (Quantity - ReservedQuantity) < AlertThreshold AND ProductLifeCycleCode=0
            ";
    }
}
