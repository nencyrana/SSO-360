using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimsForCustomer;
using MySql.Data.MySqlClient;
using System.Text;

namespace Crosslog.Crossdesk360.Application.SqlQueryBuilders
{
    public class ClaimForCustomerSqlQueryBuilder
    {
        private readonly GetClaimsForCustomerQuery query;
        private readonly int customerId;
        private readonly string getOldestCommentClaim;
        private readonly StringBuilder whereClause = new();
        private readonly List<MySqlParameter> parameters = new();

        private const string SQL_EASYCOLIS_CLAIM_GET = @"SELECT DISTINCT ifnull(brand.Label,'') as BrandName, ifnull(brand.BrandId,0) as BrandId, claimnature.Label as NatureName,
            c.Label AS Recipient,a.Login AS Attribution,claim.ClaimId, CAST(claim.ClaimId AS CHAR) AS Number, Claim.OrderNumber ,Claim.State AS GlobalState ,OrderDate, 
            LastName, CONCAT(deliveryaddress.ZipCode,' (',deliveryaddress.Country,')') AS ZipCode, `order`.StateCode AS OrderState ,claim.CreatedDate, claim.UpdatedDate,
            claim.Login ,{2} AS Comment ,COALESCE(PackReturn.TrackingNumber, pack.TrackingNumber) as Tracking,
            COALESCE(PackReturn.PackNumber, pack.PackNumber) as PackNumber, claimState.Label AS State, carrier.Name AS CarrierName, country.Name AS CountryName
            FROM claim 
            INNER JOIN ClaimNature on claim.NatureCode = ClaimNature.Code 
            LEFT JOIN claimretail on claim.ClaimId = claimRetail.ClaimId 
            LEFT JOIN Pack on claimretail.PackId = Pack.PackId
            LEFT JOIN PackReturn on claimretail.PackId = PackReturn.PackReturnId
            INNER JOIN `order` ON claim.OrderNumber = `order`.OrderNumber AND claim.CustomerId = `order`.CustomerId
            LEFT JOIN brand on brand.Code = `order`.BrandCode AND brand.CustomerId=`order`.CustomerId
            INNER JOIN claimstate ON claimstate.Code = Claim.StateCode 
            INNER JOIN deliveryaddress ON deliveryaddress.OrderNumber = `order`.OrderNumber AND deliveryaddress.CustomerId = `order`.CustomerId
            LEFT JOIN claimrecipient c ON claim.ClaimRecipientId = c.ClaimRecipientId
            LEFT JOIN authenticationuser a ON claim.OwnerAuthenticationUserId = a.AuthenticationUserId
            INNER JOIN carrier on carrier.CarrierCode= `order`.CarrierCode
            INNER JOIN country on country.Code= deliveryaddress.Country
            {3}
            WHERE claim.CustomerId = @CustomerId {0} {1}
            GROUP BY claim.ClaimId ORDER BY UpdatedDate DESC";

        public ClaimForCustomerSqlQueryBuilder(GetClaimsForCustomerQuery query, int customerId, string getOldestCommentClaim)
        {
            this.query = query;
            this.customerId = customerId;
            this.getOldestCommentClaim = getOldestCommentClaim;
        }

        public (string Sql, List<MySqlParameter> Parameters) Build()
        {
            parameters.Add(new MySqlParameter("@CustomerId", customerId));

            AddClaimStateCondition();
            AddDateConditions();
            AddStringLikeCondition("claim.ClaimId", "@ClaimId", query.ClaimId);
            AddStringLikeCondition("claim.OrderNumber", "@OrderNumber", query.OrderNumber);
            AddStringLikeCondition("deliveryaddress.Country", "@Country", query.CountryCode);

            var commentField = getOldestCommentClaim == "0" ? "claim.Comment" : "ce.Comment";
            var joinClause = getOldestCommentClaim != "0"
                ? @" JOIN claimevent ce ON claim.ClaimId = ce.ClaimId
                     JOIN (SELECT ClaimId, MIN(ClaimEventId) AS OldestClaimEventId FROM claimevent GROUP BY ClaimId) subquery
                     ON ce.ClaimId = subquery.ClaimId AND ce.ClaimEventId = subquery.OldestClaimEventId"
                : "";

            string sql = string.Format(SQL_EASYCOLIS_CLAIM_GET, "", whereClause, commentField, joinClause);
            return (sql, parameters);
        }

        private void AddClaimStateCondition()
        {
            if (query.ClaimState != -2)
            {
                if (query.ClaimState != -1)
                {
                    whereClause.Append(" AND claim.StateCode = @ClaimState");
                    parameters.Add(new MySqlParameter("@ClaimState", query.ClaimState));
                }
                else
                {
                    whereClause.Append(" AND claim.StateCode IN (0,1,2,3,12,15,20,21)");
                }
            }
        }

        private void AddDateConditions()
        {
            if (query.DateDebut.HasValue)
            {
                whereClause.Append(" AND claim.CreatedDate >= @DateDebut");
                parameters.Add(new MySqlParameter("@DateDebut", query.DateDebut.Value.Date));
            }

            if (query.DateFin.HasValue)
            {
                whereClause.Append(" AND claim.CreatedDate <= @DateFin");
                parameters.Add(new MySqlParameter("@DateFin", query.DateFin.Value.Date));
            }
        }

        private void AddStringLikeCondition(string column, string paramName, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                whereClause.Append($" AND {column} LIKE {paramName}");
                parameters.Add(new MySqlParameter(paramName, $"%{value}%"));
            }
        }
    }
}
