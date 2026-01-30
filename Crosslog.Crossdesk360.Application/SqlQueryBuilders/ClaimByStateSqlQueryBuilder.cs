using MySql.Data.MySqlClient;
using System.Globalization;

namespace Crosslog.Crossdesk360.Application.SqlQueryBuilders
{
    public class ClaimByStateSqlQueryBuilder
    {
        private readonly int customerId;
        private readonly int state;
        private readonly string getOldestCommentClaim;
        private readonly List<MySqlParameter> parameters = new();

        private const string SQL = @"
            SELECT
              claim.ClaimId,
              CAST(claim.ClaimId AS CHAR) AS Number,
              Claim.OrderNumber,
              Claim.State                   AS GlobalState,
              claim.CreatedDate,
              claim.UpdatedDate,
              claim.Login,
              {0}                           AS Comment,
              claimState.Label              AS State,
              carrier.Name                  AS CarrierName,
              country.Name                  AS CountryName
            FROM claim
              INNER JOIN claimstate 
                ON claimstate.Code = Claim.StateCode
              INNER JOIN `order`
                ON claim.OrderNumber = `order`.OrderNumber
               AND claim.CustomerId   = `order`.CustomerId
              INNER JOIN deliveryaddress
                ON deliveryaddress.OrderNumber = `order`.OrderNumber
               AND deliveryaddress.CustomerId   = `order`.CustomerId
              INNER JOIN carrier
                ON carrier.CarrierCode = `order`.CarrierCode
              INNER JOIN country
                ON country.Code = deliveryaddress.Country
              {1}
            WHERE Claim.CustomerId = ?CustomerId
              AND Claim.State      = ?State
            ORDER BY UpdatedDate DESC
        ";

        public ClaimByStateSqlQueryBuilder(int customerId, int state, string getOldestCommentClaim)
        {
            this.customerId = customerId;
            this.state = state;
            this.getOldestCommentClaim = getOldestCommentClaim;
        }

        public (string Sql, List<MySqlParameter> Parameters) Build()
        {
            parameters.Add(new MySqlParameter("CustomerId", customerId));
            parameters.Add(new MySqlParameter("State", state));

            string commentField = getOldestCommentClaim == "0" ? "claim.Comment"
                : "ce.Comment";

            string joinClause = getOldestCommentClaim == "0"
                ? ""
                : @"
                  JOIN claimevent ce 
                    ON claim.ClaimId = ce.ClaimId
                  JOIN (
                    SELECT claimId,
                           MIN(ClaimEventId) AS OldestClaimEventId
                      FROM claimevent
                     GROUP BY claimId
                  ) subquery
                    ON ce.claimId      = subquery.claimId
                   AND ce.ClaimEventId = subquery.OldestClaimEventId
                ";

            var sql = string.Format(CultureInfo.InvariantCulture, SQL, commentField, joinClause);

            return (sql, parameters);
        }
    }
}
