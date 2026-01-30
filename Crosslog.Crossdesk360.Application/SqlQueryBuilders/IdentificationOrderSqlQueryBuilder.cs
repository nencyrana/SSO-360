using Crosslog.Crossdesk360.Application.Features.IdentificationOrder.GetIdentificationOrders;
using Crosslog.Crossdesk360.Domain.Helpers;

namespace Crosslog.Crossdesk360.Application.SqlQueryBuilders
{
    public static class IdentificationOrderQueries
    {
        public static string BuildIdentificationOrderQuery(IdentificationOrderQuery query, int customerId)
        {
            var todayNumber = "DCF_" + DateTime.Now.ToString("yyyyMMdd");
            var where = "1=1"; // always true, so we can safely append with ANDs

            if (query.OrderNumber != todayNumber)
            {
                where += " AND (SupplierOrder.State = 20 OR SupplierOrder.State = 10)";
            }

            if (!string.IsNullOrEmpty(query.OrderNumber))
            {
                where += $" AND OrderNumber = '{query.OrderNumber}'";
            }
            else
            {
                if (!string.IsNullOrEmpty(query.SupplierName))
                {
                    where += $" AND SupplierName LIKE '%{query.SupplierName}%'";
                }

                if (!string.IsNullOrEmpty(query.ProductLabel) || query.ProductsCodes?.Count > 0)
                {
                    var subQuery = $@"
                    SELECT OrderNumber
                    FROM SupplierOrderRetail 
                    INNER JOIN Product ON Product.ProductCode = SupplierOrderRetail.ProductCode
                    WHERE SupplierOrderRetail.CustomerId = {customerId}
                      AND Product.CustomerId = {customerId}
                      AND (SupplierOrderRetail.InitialQuantity - SupplierOrderRetail.CurrentQuantity) > 0
                ";

                    if (query.ProductsCodes?.Count > 0)
                    {
                        subQuery += " AND (";

                        foreach (var code in query.ProductsCodes)
                        {
                            var safeCode = code.Replace("'", "''"); // escape quotes
                            subQuery += $" (Product.ProductCode = '{safeCode}' OR Product.BarCode = '{safeCode}' OR Product.ExternalCode = '{safeCode}' OR Product.BarCodeInternal = '{safeCode}') OR ";
                        }

                        subQuery = subQuery.Substring(0, subQuery.Length - 4) + ")"; // remove last OR
                        subQuery += $" GROUP BY OrderNumber HAVING COUNT(OrderNumber) = {query.ProductsCodes.Count}";
                    }
                    else
                    {
                        subQuery += $@"
                        AND (ProductName LIKE '%{query.ProductLabel}%' 
                          OR Product.ProductCode LIKE '%{query.ProductLabel}%'
                          OR Product.ProductCodeInformation LIKE '%{query.ProductLabel}%'
                          OR Product.Description LIKE '%{query.ProductLabel}%'
                          OR BarCode LIKE '%{query.ProductLabel}%'
                          OR ExternalCode LIKE '%{query.ProductLabel}%')
                        GROUP BY OrderNumber
                    ";
                    }

                    where += $" AND OrderNumber IN ({subQuery})";
                }
            }

            var sql = $@"
            SELECT OrderNumber, SupplierOrder.SupplierName, State, CreatedDate, SupplierOrder.UpdatedDate 
            FROM SupplierOrder
            WHERE CustomerId = {customerId} AND {where}
            ORDER BY SupplierOrder.UpdatedDate DESC
        ";

            return sql;
        }
        public static SqlBuilder SQL_COMMANDE_FOURNISSEUR_PRODUIT_SEARCH(int customerId, string orderNumber, string productCode, string productLabel)
        {
            var builder = SqlBuilder.FromRaw("SupplierOrderRetail")
                        .JoinRaw("INNER JOIN Product ON Product.CustomerId=@CustomerId AND Product.ProductCode=SupplierOrderRetail.ProductCode")
                        .JoinRaw("LEFT JOIN Location ON Location.CustomerId=@CustomerId AND Location.ProductCode=Product.ProductCode")
                        .JoinRaw("LEFT JOIN SupplierOrder ON SupplierOrder.CustomerId=@CustomerId AND SupplierOrder.OrderNumber=@OrderNumber")
                        .WhereRaw("SupplierOrderRetail.OrderNumber = @OrderNumber")
                        .SelectRaw(@"ResupplyThreshold, PickingSector, SupplierOrderRetailId, 
                                     ProductAssortmentId, DefaultLocationType, CategoryTypeCode, 
                                     ProductBillingTypeId, Description, ProductLotId, 
                                     PickingQuantity, SupplierOrderRetail.OrderNumber, SupplierOrderRetail.ProductCode, 
                                     SupplierOrderRetail.ProductLotCode, ExpiredDate, InitialQuantity, 
                                     CurrentQuantity, DockingQuantity, ProductName, 
                                     PictureUrl, Sector, Location.Code, Reserve, Full, 
                                     Location.Quantity, Weight, CalculatedWeight, BarCode, 
                                     ExternalCode, ProductCodeInformation, BarCodeInternal, 
                                     LotManaged, ReceiptQuantity, ReceiptReserveQuantity, 
                                     Location.Type, StockRatio, SupplierOrder.Comment")
                        .OrderBy("Product.ProductName");

            builder.AddParameter("OrderNumber", orderNumber);

            if (!string.IsNullOrEmpty(productCode))
            {
                builder.WhereRaw("SupplierOrderRetail.ProductCode = @ProductCode");
                builder.AddParameter("ProductCode", productCode);
            }
            else if (!string.IsNullOrEmpty(productLabel))
            {
                builder.WhereRaw("Product.ProductName LIKE @ProductLabel");
                builder.AddParameter("ProductLabel", "%" + productLabel + "%");
            }

            builder.AddParameter("CustomerId", customerId);

            return builder;
        }
        public static SqlBuilder SQL_GET_SUPPLIER_ARRIVAL_STATUS(int customerId, int arrivalRetailId)
        {
            var builder = SqlBuilder.FromRaw("supplierarrivalretail")
                        .JoinRaw("INNER JOIN supplierarrival ON supplierarrivalretail.SupplierArrivalId = supplierarrival.SupplierArrivalId")
                        .WhereRaw("SupplierArrivalRetailId = @ArrivalRetailId AND CustomerId=@CustomerId")
                        .SelectRaw("supplierarrivalretail.State, CustomerId");

                builder.AddParameter("ArrivalRetailId", arrivalRetailId);
                builder.AddParameter("CustomerId", customerId);

            return builder;
        }
        public static SqlBuilder SQL_GET_SUPPLIER_ARRIVAL_CUSTOMERID(int arrivalRetailId)
        {
            var builder = SqlBuilder.FromRaw("supplierarrivalretail SAR")
                        .JoinRaw("INNER JOIN supplierarrival SA ON SAR.SupplierArrivalId = SA.SupplierArrivalId")
                        .WhereRaw("SupplierArrivalRetailId = @ArrivalRetailId")
                        .SelectRaw("CustomerId");
            builder.AddParameter("ArrivalRetailId", arrivalRetailId);

            return builder;
        }
        public static SqlBuilder SQL_ORDER_LINES_GET(int customerId, string orderNumber)
        {
            var builder = SqlBuilder
                .FromRaw("orderline OL")
                .JoinRaw("INNER JOIN Product P ON P.ProductId = OL.ProductId")
                .WhereRaw("OL.CustomerId = @CustomerId")
                .WhereRaw("OL.OrderNumber = @OrderNumber")
                .WhereRaw("OL.Type = 'P'")
                .SelectRaw("P.ProductId, P.ProductCode, OL.Quantity, OL.CurrentQuantity");

            builder.AddParameter("CustomerId", customerId);
            builder.AddParameter("OrderNumber", orderNumber);

            return builder;
        }
        public static SqlBuilder SQL_LOCATION_GET(int customerId, string code)
        {
            var builder = SqlBuilder
                .FromRaw("Location L")
                .JoinRaw("LEFT JOIN ProductLot PL ON PL.ProductLotId = L.ProductLotId")
                .JoinRaw("LEFT JOIN ZoneDynamic ZD ON ZD.ZoneDynamicId = L.ZoneDynamicId")
                .JoinRaw("LEFT JOIN MasterZoneDynamic MZD ON MZD.MasterZoneDynamicId = ZD.MasterZoneDynamicId")
                .JoinRaw("LEFT JOIN ProductVariant PV ON PV.ProductVariantId = L.ProductVariantId")
                .WhereRaw("L.CustomerId = @CustomerId")
                .WhereRaw("L.ProductCode = @ProductCode")
                .WhereRaw("L.Type <> 'R'")
                .SelectRaw(@"L.*, 
                     MZD.*, 
                     PL.ExpiredDate, 
                     L.ProductLotCode, 
                     PV.Quantity AS QuantityVariant")
                .OrderBy("PL.ExpiredDate, L.ProductLotCode, PV.Quantity DESC, L.Quantity, L.PickingOrder, L.Code");

            builder.AddParameter("CustomerId", customerId);
            builder.AddParameter("ProductCode", code);

            return builder;
        }

        public const string SQL_BURST_GLOBAL_IS_DOUBLOON_GET =
                    @"WITH CustomerBarCodes AS (
                        SELECT 
                            CASE Multeplixor.num 
                                WHEN 1 THEN product.productcode 
                                WHEN 2 THEN product.externalcode
                                WHEN 3 THEN product.barcode
                                WHEN 4 THEN product.barcodeinternal
                                WHEN 5 THEN productbarcode.BarCode
                            END AS BarCode
                        FROM
                            product 
                            CROSS JOIN (SELECT 1 num UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5) Multeplixor
                            LEFT JOIN productbarcode ON Multeplixor.num = 5 AND product.ProductId = productbarcode.ProductId
                        WHERE 
                            product.CustomerId = @CustomerId
                            AND product.ProductCode = @ProductCode
                            AND COALESCE(TRIM(
                                CASE Multeplixor.num 
                                    WHEN 1 THEN product.productcode 
                                    WHEN 2 THEN product.externalcode
                                    WHEN 3 THEN product.barcode
                                    WHEN 4 THEN product.barcodeinternal
                                    WHEN 5 THEN productbarcode.BarCode
                                END
                            ), '') <> ''
                    ),
                    OtherCustomersProducts AS (
                        SELECT 
                            BurstGlobalId,
                            product.ProductId,
                            product.CustomerId,
                            product.ProductCode, 
                            Multeplixor.num,
                            CASE Multeplixor.num 
                                WHEN 1 THEN product.productcode 
                                WHEN 2 THEN product.externalcode
                                WHEN 3 THEN product.barcode
                                WHEN 4 THEN product.barcodeinternal
                                WHEN 5 THEN productbarcode.BarCode
                            END AS BarCode
                        FROM
                            burstglobal 
                            INNER JOIN product ON burstglobal.CustomerId = product.CustomerId AND burstglobal.ProductCode = product.ProductCode
                            INNER JOIN customer ON product.CustomerId = customer.CustomerId 
                            CROSS JOIN (SELECT 1 num UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5) Multeplixor
                            LEFT JOIN productbarcode ON Multeplixor.num = 5 AND product.ProductId = productbarcode.ProductId
                        WHERE
                            burstglobal.WarehouseId = @WarehouseId
                            AND burstglobal.CustomerId <> @CustomerId
                            AND burstglobal.state IN (0,1) 
                            AND burstglobal.doubloon = 0
                            AND COALESCE(TRIM(
                                CASE Multeplixor.num 
                                    WHEN 1 THEN product.productcode 
                                    WHEN 2 THEN product.externalcode
                                    WHEN 3 THEN product.barcode
                                    WHEN 4 THEN product.barcodeinternal
                                    WHEN 5 THEN productbarcode.BarCode
                                END
                            ), '') <> ''
                    )
                    SELECT 
                        OtherCustomersProducts.BurstGlobalId
                    FROM 
                        OtherCustomersProducts inner join CustomerBarCodes on OtherCustomersProducts.BarCode = CustomerBarCodes.BarCode";

        public static SqlBuilder SQL_MAIL_CLOTURE_GET(int customerId, string supplierOrderNumber)
        {
            var builder = SqlBuilder
                .FromRaw("supplierorderretail")
                .JoinRaw("INNER JOIN supplierorder ON supplierorderretail.OrderNumber = supplierorder.OrderNumber AND supplierorderretail.CustomerId = supplierorder.CustomerId")
                .JoinRaw("INNER JOIN supplierorderstate ON supplierorder.State = supplierorderstate.Code")
                .WhereRaw("supplierorder.OrderNumber = @SupplierOrderNumber AND supplierorder.CustomerId = @CustomerId")
                .SelectRaw(@"supplierorderretail.ProductCode, 
                     supplierorderretail.InitialQuantity, 
                     supplierorderretail.CurrentQuantity, 
                     supplierorder.OrderNumber, 
                     supplierorder.SupplierName, 
                     supplierorderstate.Label AS State");

            builder.AddParameter("SupplierOrderNumber", supplierOrderNumber);
            builder.AddParameter("CustomerId", customerId);

            return builder;
        }
        public static SqlBuilder SQL_SUPPLIER_ORDER_RETAIL_GET(int customerId, string orderNumber)
        {
                var builder = SqlBuilder
                    .FromRaw("SupplierOrderRetail")
                    .JoinRaw("INNER JOIN Product ON Product.ProductCode = SupplierOrderRetail.ProductCode AND Product.CustomerId = @CustomerId")
                    .WhereRaw("SupplierOrderRetail.CustomerId = @CustomerId AND SupplierOrderRetail.OrderNumber = @OrderNumber")
                    .SelectRaw(@"
                SupplierOrderRetail.ProductCode,
                SupplierOrderRetail.InitialQuantity,
                SupplierOrderRetail.CurrentQuantity,
                Product.BarCode,
                Product.ExternalCode,
                Product.BarCodeInternal
            ");

                builder.AddParameter("CustomerId", customerId);
                builder.AddParameter("OrderNumber", orderNumber);

                return builder;
        }

    }
}
