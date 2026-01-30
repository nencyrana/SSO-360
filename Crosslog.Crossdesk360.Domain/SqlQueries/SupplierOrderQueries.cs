namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public static class SupplierOrderQueries
    {
        public const string SQL_SUPPLIER_ORDER_DETAIL = @"
            select 
                CASE so.DeliveryOrderState
                        WHEN 0 THEN 'Non vérifié'
                        WHEN 1 THEN 'Conforme au BL'
                        WHEN 2 THEN 'Non conforme BL'
                        WHEN 3 THEN 'Pas de BL'
                    END AS DeliveryOrderState,
                so.SupplierOrderId, 
                so.OrderNumber,
                so.CustomsDeclarationId, 
                so.CreatedDate, 
                so.Comment,
                so.OrderedDate,
                so.ArrivalDate,
                so.DeliveryOrderNumber,
                so.ExternalOrderNumber,
                so.DeliveryDate,
                SupplierName,
                State,
                Label,
                sum(InitialQuantity) as InitialQuantity, 
                sum(CurrentQuantity) as CurrentQuantity,
                coalesce((
                    select sum(se.QuantityMovement)
                        from StockEvent se
                        where se.CustomerId = so.CustomerId
                            and se.MovementId = so.OrderNumber
                            and se.MovementCode = '10'
                    ),0) as TotalOrderedQuantity
                from supplierorder so
                    INNER JOIN supplierorderstate sos ON so.State = sos.Code  
                    inner join SupplierOrderRetail sor on sor.CustomerId=so.CustomerId
                    and sor.OrderNumber=so.OrderNumber 
                    where so.CustomerId=@CustomerId and  so.OrderNumber=@OrderNumber  
                group by so.OrderNumber,State,SupplierName 
        ";

        public const string SQL_SUPPLIER_ORDER_LINES_GET = @"
            select 
                sor.ProductCode, 
                p.ExternalCode, 
                p.TvaCode, 
                p.UnitPriceIncludingTva, 
                p.BarCode,
                p.Supplier, 
                ProductName, 
                InitialQuantity, 
                CurrentQuantity, 
                COALESCE(SUM(QuantityMovement), 0) AS TotalQuantityMovement 
            from supplierOrderRetail sor
                inner join Product p on sor.ProductCode = p.ProductCode and p.CustomerId=@CustomerId 
                left join stockevent se on se.ProductCode = p.ProductCode and se.CustomerId=@CustomerId AND se.MovementId=@OrderNumber and MovementCode = '10' 
                WHERE sor.CustomerId=@CustomerId and sor.OrderNumber=@OrderNumber 
            GROUP BY 
                sor.ProductCode, 
                p.ExternalCode, 
                p.TvaCode, 
                p.UnitPriceIncludingTva, 
                p.BarCode,
                p.Supplier, 
                ProductName, 
                InitialQuantity, 
                CurrentQuantity
        ";

        public const string SQL_SUPPLIER_ORDER_MOVEMENTS_GET = @"
            select 
                sos.Label,
                soe.State, 
                soe.CreatedLogin, 
                soe.Comment,
                soe.CreatedDate, 
                soe.Code, 
                soe.SupplierOrderEventId,
                soe.OrderNumber
            from supplierOrderEvent soe inner join supplierorderstate sos on 
                soe.State = sos.Code 
                where soe.OrderNumber=?OrderNumber and soe.CustomerId=?CustomerId
        ";

        public const string SQL_SUPPLIER_ORDER_STORAGE_GET = @"
            select 
                sar.SupplierArrivalId, 
                sar.SupplierArrivalRetailId, 
                p.ProductCode, 
                p.ProductName, 
                QuantityMovement, 
                SupplierArrivalRetailDate, 
                ActionDate, 
                Date, 
                Time 
            FROM stockevent se
                inner join product p ON p.CustomerId=?CustomerId and se.ProductCode = p.ProductCode
                left join supplierarrivalretail sar ON se.SupplierArrivalRetailId = sar.SupplierArrivalRetailId
                where se.CustomerId=?CustomerId AND MovementId=?OrderNumber and MovementCode='10'
        ";
    }
}
