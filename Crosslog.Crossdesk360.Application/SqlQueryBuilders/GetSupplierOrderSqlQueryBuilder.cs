using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrders;
using Crosslog.Crossdesk360.Domain.Helpers;
using MySql.Data.MySqlClient;
using System.Text;

namespace Crosslog.Crossdesk360.Application.SqlQueryBuilders
{
    public class SqlQueryWithParams
    {
        public string Sql { get; set; } = string.Empty;
        public MySqlParameter[] Parameters { get; set; } = [];
    }
    public static class GetSupplierOrderSqlQueryBuilder
    {
        public static SqlQueryWithParams BuildQuery(GetSupplierOrdersQuery query, int customerId)
        {
            var sqlBuilder = new StringBuilder(@"
                SELECT 
                    CASE so.DeliveryOrderState
                            WHEN 0 THEN 'Non vérifié'
                            WHEN 1 THEN 'Conforme au BL'
                            WHEN 2 THEN 'Non conforme BL'
                            WHEN 3 THEN 'Pas de BL'
                        END AS DeliveryOrderState,
                    so.OrderNumber,
                    so.State,
                    so.SupplierName,
                    so.ArrivalDate, 
                    so.OrderedDate, 
                    SUM(sor.InitialQuantity) AS InitialQuantity, 
                    SUM(sor.CurrentQuantity) AS CurrentQuantity,
                    so.DeliveryDate,
                    sos.Label AS StateLabel,
                    COUNT(CASE WHEN sor.CurrentQuantity > sor.InitialQuantity THEN 1 ELSE NULL END) AS ToleratedRetailCount,
                    CASE WHEN COUNT(CASE WHEN sor.CurrentQuantity > sor.InitialQuantity THEN 1 ELSE NULL END) > 0
                             THEN 'Oui'
                             ELSE 'Non'
                    END AS ReceptionTolerance,
                    COALESCE((
                        SELECT SUM(se.QuantityMovement)
                        FROM StockEvent se
                        WHERE se.CustomerId = so.CustomerId
                          AND se.MovementId = so.OrderNumber
                          AND se.MovementCode = '10'
                    ),0) AS TotalOrderedQuantity,
                    CASE WHEN so.State IN ('10','20')
                         THEN SUM(sor.InitialQuantity)
                         ELSE SUM(sor.CurrentQuantity)
                    END AS TotalQuantity
                FROM SupplierOrder so
                INNER JOIN SupplierOrderState sos
                    ON TRIM(so.State) = TRIM(sos.Code)
                INNER JOIN SupplierOrderRetail sor 
                    ON sor.CustomerId = so.CustomerId 
                    AND sor.OrderNumber = so.OrderNumber 
                LEFT JOIN SupplierOrderEvent soe 
                    ON soe.CustomerId = so.CustomerId 
                    AND soe.OrderNumber = so.OrderNumber
                WHERE so.CustomerId = @CustomerId
                  AND so.CreatedDate >= DATE_ADD(NOW(), INTERVAL -30 DAY) 
            ");

            var parameters = new List<MySqlParameter>
            {
                new MySqlParameter("CustomerId", customerId)
            };

            if (query.QuickSearch && !string.IsNullOrEmpty(query.SearchTerm))
            {
                sqlBuilder.Append(@" AND (
                    LOWER(so.OrderNumber) LIKE @SearchTerm
                    OR so.SupplierName LIKE @SearchTerm
                    OR sos.Label LIKE @SearchTerm
                    OR so.State LIKE @SearchTerm
                    OR so.ArrivalDate LIKE @SearchTerm
                    OR so.OrderedDate LIKE @SearchTerm
                    OR so.DeliveryDate LIKE @SearchTerm
                    OR sor.CurrentQuantity LIKE @SearchTerm
                    OR sor.InitialQuantity LIKE @SearchTerm
                    OR CASE so.DeliveryOrderState
                        WHEN '0' THEN 'Non vérifié'
                        WHEN '1' THEN 'Conforme au BL'
                        WHEN '2' THEN 'Non conforme BL'
                        WHEN '3' THEN 'Pas de BL'
                        ELSE 'Inconnu'
                      END LIKE @SearchTerm
                    OR CASE WHEN sor.CurrentQuantity > sor.InitialQuantity THEN 'Oui' ELSE 'Non' END LIKE @SearchTerm
                )");

                parameters.Add(new MySqlParameter("SearchTerm", $"%{query.SearchTerm.ToLower()}%"));
            }
            if (!string.IsNullOrEmpty(query.SupplierName))
            {
                sqlBuilder.Append(" AND so.SupplierName LIKE @SupplierName ");
                parameters.Add(new MySqlParameter("SupplierName", $"%{query.SupplierName}%"));
            }
            if (!string.IsNullOrEmpty(query.OrderNumber))
            {
                sqlBuilder.Append(" AND so.OrderNumber LIKE @OrderNumber ");
                parameters.Add(new MySqlParameter("OrderNumber", $"%{query.OrderNumber}%"));
            }
            if (!string.IsNullOrEmpty(query.StateLabel))
            {
                sqlBuilder.Append(" AND sos.Label LIKE @StateLabel ");
                parameters.Add(new MySqlParameter("StateLabel", $"%{query.StateLabel}%"));
            }
            if (!string.IsNullOrEmpty(query.ProductCode))
            {
                sqlBuilder.Append(" AND sor.ProductCode LIKE @ProductCode ");
                parameters.Add(new MySqlParameter("ProductCode", $"%{query.ProductCode}%"));
            }
            if (query.DateCreaDebut.HasValue)
            {
                sqlBuilder.Append(" AND so.CreatedDate >= @DateCreaDebut ");
                parameters.Add(new MySqlParameter("DateCreaDebut", query.DateCreaDebut));
            }
            if (query.DateCreaFin.HasValue)
            {
                sqlBuilder.Append(" AND so.CreatedDate <= @DateCreaFin ");
                parameters.Add(new MySqlParameter("DateCreaFin", query.DateCreaFin));
            }
            if (query.DateEtatDebut.HasValue)
            {
                sqlBuilder.Append(" AND soe.CreatedDate >= @DateEtatDebut ");
                parameters.Add(new MySqlParameter("DateEtatDebut", query.DateEtatDebut));
            }
            if (query.DateEtatFin.HasValue)
            {
                sqlBuilder.Append(" AND soe.CreatedDate <= @DateEtatFin ");
                parameters.Add(new MySqlParameter("DateEtatFin", query.DateEtatFin));
            }
            if (!string.IsNullOrEmpty(query.SupplierArrivalRetailId))
            {
                sqlBuilder.Append(@" AND so.OrderNumber IN (
                    SELECT se.MovementId
                    FROM StockEvent se
                    WHERE se.CustomerId = @CustomerId
                      AND se.SupplierArrivalRetailId = @SupplierArrivalRetailId
                )");
                parameters.Add(new MySqlParameter("SupplierArrivalRetailId", query.SupplierArrivalRetailId));
            }

            sqlBuilder.Append(@"
                GROUP BY 
                    so.OrderNumber,
                    so.State,
                    so.SupplierName,
                    so.ArrivalDate, 
                    so.OrderedDate,
                    so.DeliveryDate,
                    sos.Label
            ");
            return new SqlQueryWithParams
            {
                Sql = sqlBuilder.ToString(),
                Parameters = parameters.ToArray()
            };
        }
    }
}
