using Crosslog.Crossdesk360.Application.Features.Product.GetProductList;
using MySql.Data.MySqlClient;
using System.Text;
using System.Text.RegularExpressions;

namespace Crosslog.Crossdesk360.Application.SqlQueryBuilders
{
    public class ProductSearchSqlQueryBuilder
    {
        private readonly GetProductListQuery query;
        private readonly int customerId;
        private readonly StringBuilder whereClause = new StringBuilder();
        private readonly List<MySqlParameter> parameters = new();

        private const string BaseSql = @"
        SELECT 
            Product.*, 
            ProductBillingType.Label AS ProductBillingType,
            ProductNature.Label AS ProductNature
        FROM 
            Product 
        INNER JOIN 
            ProductNature ON Product.Nature = ProductNature.Code 
        LEFT JOIN 
            ProductBillingType ON Product.ProductBillingTypeId = ProductBillingType.ProductBillingTypeId 
        WHERE 
            Product.CustomerId = @CustomerId {0} 
        ORDER BY 
            Product.ProductName";

        public ProductSearchSqlQueryBuilder(GetProductListQuery query, int customerId)
        {
            this.query = query;
            this.customerId = customerId;
        }

        public (string Sql, List<MySqlParameter> Parameters) Build()
        {
            parameters.Add(new MySqlParameter("@CustomerId", customerId));

            var likeChar = query.IsBarCode ? "" : "%";

            if (query.IsQuickSearch && !string.IsNullOrEmpty(query.ProductAnyCode))
            {
                AddLike("@ProductCode", query.ProductAnyCode, likeChar);
                whereClause.Append(" AND (ProductCode LIKE @ProductCode OR BarCode LIKE @ProductCode OR ExternalCode LIKE @ProductCode OR ProductName LIKE @ProductCode)");
                whereClause.Append(" AND ProductLifeCycleCode = 0 ");
            }
            else
            {
                AddLikeCondition("ProductCode", query.ProductAnyCode, likeChar);
                AddLikeCondition("ProductName", query.Libelle, likeChar);
                AddLikeCondition("BarCode", query.BarCode, likeChar);
                AddLikeCondition("Model", query.Modele, likeChar);
                AddLikeCondition("ExternalCode", query.ProductCodeExternal, likeChar);
                AddLikeCondition("Supplier", query.NomFournisseur, likeChar);

                if (query.ProductLifeCycle.HasValue)
                    AddEqualCondition("ProductLifeCycleCode", query.ProductLifeCycle);

                if (!string.IsNullOrEmpty(query.ProductType))
                    AddEqualCondition("Type", query.ProductType);

                if (query.ProductCategory != null)
                    AddEqualCondition("CategoryTypeCode", query.ProductCategory);
                if (query.ProductStock.HasValue)
                    BuildStockConditions(query.ProductStock.Value);
                BuildDateConditions(query.DateDebut, query.DateFin);
            }

            var sql = string.Format(BaseSql, whereClause)
            .Replace("\r", "")
            .Replace("\n", "");
            sql = Regex.Replace(sql, @"\s+", " ");

            return (sql.Trim(), parameters);

        }

        private void AddLikeCondition(string column, string value, string likeChar)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var paramName = $"@{column}";
                whereClause.Append($" AND {column} LIKE {paramName}");
                parameters.Add(new MySqlParameter(paramName, $"{likeChar}{value}{likeChar}"));
            }
        }

        private void AddEqualCondition(string column, object value)
        {
            var paramName = $"@{column}";
            whereClause.Append($" AND {column} = {paramName}");
            parameters.Add(new MySqlParameter(paramName, value));
        }

        private void AddLike(string paramName, string value, string likeChar)
        {
            parameters.Add(new MySqlParameter(paramName, $"{likeChar}{value}{likeChar}"));
        }

        private void BuildStockConditions(int productStock)
        {
            switch (productStock)
            {
                case 0: whereClause.Append(" AND ((Quantity - ReservedQuantity) > 0) "); break;
                case 1: whereClause.Append(" AND Quantity > 0 "); break;
                case 2: whereClause.Append(" AND Quantity = 0 "); break;
                case 3: whereClause.Append(" AND (ReceiptQuantity + ReceiptTransfertQuantity + ReceiptReserveQuantity) > 0 "); break;
                case 4: whereClause.Append(" AND RubbishQuantity > 0 "); break;
            }
        }

        private void BuildDateConditions(string dateDebut, string dateFin)
        {
            if (!string.IsNullOrEmpty(dateDebut) || !string.IsNullOrEmpty(dateFin))
            {
                var start = string.IsNullOrEmpty(dateDebut) ? new DateTime(1900, 1, 1) : DateTime.Parse(dateDebut);
                var end = string.IsNullOrEmpty(dateFin) ? new DateTime(2900, 1, 1) : DateTime.Parse(dateFin);

                whereClause.Append(" AND LastPickingDate >= @StartDate AND LastPickingDate <= @EndDate");

                parameters.Add(new MySqlParameter("@StartDate", MySqlDbType.Date) { Value = start.Date });
                parameters.Add(new MySqlParameter("@EndDate", MySqlDbType.Date) { Value = end.Date });
            }
        }

    }

}
