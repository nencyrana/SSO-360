namespace Crosslog.Crossdesk360.Infrastructure.SqlQueries
{
    public class IncidentsQueries
    {
        public const string SQL_TOPPAGE_CLAIM_GET = @"
            SELECT State,COUNT(1) AS Total FROM claim WHERE CustomerId = @CustomerId AND   claim.StateCode in (0,1,2,3,12,15,20,21) GROUP BY State
            ";
        public const string SQL_TOPPAGE_BRANDFILTERED_CLAIM_GET = @"
            SELECT State, COUNT(1) AS Total FROM claim
            inner join `order` o ON claim.CustomerId = o.CustomerId AND claim.OrderNumber = o.OrderNumber
            inner JOIN Brand ON claim.CustomerId = brand.CustomerId AND o.BrandCode = brand.Code
            WHERE o.CustomerId = @CustomerId AND Brand.BrandId IN(SELECT BrandId FROM authenticationUserBrand WHERE AuthenticationUserId = @AuthenticationUserId) AND claim.StateCode in (0, 1, 2, 3, 12, 15) GROUP BY State";
        public const string SQL_CLAIM_BY_STATE_GET =
            @"SELECT claim.ClaimId, CAST(claim.ClaimId AS CHAR) AS Number, Claim.OrderNumber, Claim.State AS GlobalState, claim.CreatedDate, claim.UpdatedDate,claim.Login , {0} AS Comment , claimState.Label AS State,
                carrier.Name AS CarrierName, country.Name AS CountryName
            FROM claim  INNER JOIN claimstate ON  claimstate.Code = Claim.StateCode
            INNER JOIN `order` ON claim.OrderNumber = `order`.OrderNumber AND claim.CustomerId = `order`.CustomerId
            INNER JOIN deliveryaddress ON deliveryaddress.OrderNumber = `order`.OrderNumber AND deliveryaddress.CustomerId = `order`.CustomerId
            INNER JOIN carrier on carrier.CarrierCode= `order`.CarrierCode
            INNER JOIN country on country.Code= deliveryaddress.Country
            {1}
            WHERE Claim.CustomerId = ?CustomerId and Claim.State = ?State  ORDER BY UpdatedDate DESC ";//LIMIT ?TopX
        public const string SQL_CLAIM_INVOICEREQUIRED_GET =
           @"select Carrier.ClaimInvoice 
            from Claim 
            inner join ClaimRetail on Claim.ClaimId=ClaimRetail.ClaimId
            inner join Pack on ClaimRetail.PackId=Pack.PackId
            inner join Carrier on Carrier.CarrierId=Pack.CarrierId
            where Claim.ClaimId=?ClaimId;";
        public const string SQL_CLAIMRELATIONSHIPEMAIL_GET =
           @"select ClaimRelationshipEmail 
            from carrier 
            inner join `Order` on carrier.CarrierCode = `Order`.CarrierCode
            where `Order`.OrderNumber=?OrderNumber and `Order`.CustomerId=?CustomerId";
        public const string SQL_CLAIM_GET = @"
        select deliveryaddress.LastName, deliveryaddress.ZipCode, ifnull(brand.Label,'') as BrandName, pack.PackNumber, BrandId,
               ClaimCategory.ClaimCategoryId, ClaimCategory.Label as ClaimCategoryLabel, ClaimNature.Label as NatureName,
               OwnerAuthenticationUserId, ClaimNature.Code as NatureCode, Claim.ClaimId, Claim.CustomerId, Claim.Comment,
               Claim.ClaimRecipientId, Claim.CreatedDate, Claim.Login, Claim.OrderNumber, Claim.CustomerInvoiceId,
               Claim.CarrierInvoiceId, Claim.State, Claim.StateCode, Claim.ExternalReference
        from Claim
        inner join ClaimNature on Claim.NatureCode = ClaimNature.Code
        inner join `order` on claim.OrderNumber = `order`.OrderNumber and Claim.CustomerId = `order`.CustomerId
        inner join deliveryaddress on deliveryaddress.OrderNumber = `order`.OrderNumber and deliveryaddress.CustomerId = claim.CustomerId
        left join pack on `order`.OrderId = pack.OrderId
        left join Brand on brand.Code = `order`.BrandCode and brand.CustomerId = `order`.CustomerId
        left join ClaimCategory on claim.ClaimCategoryId = ClaimCategory.ClaimCategoryId
        where Claim.ClaimId = ?ClaimId";

        public const string SQL_CLAIM_TRACKING_RETURN_GET =
        @"select  packReturn.TrackingNumber as Label,c.Name as Information,c.TrackingUrl as Id from claimretail inner JOIN packReturn ON claimretail.PackId = packReturn.packReturnid
            inner JOIN `order` o ON packReturn.ordernumber = o.ordernumber and o.CustomerId = packreturn.CustomerId INNER JOIN Carrier c ON packReturn.CarrierCode = c.CarrierCode
            where claimretail.ClaimId=?ClaimId";

        public const string SQL_CLAIM_TRACKING_GET =
           @"select  pack.TrackingNumber, c.Name, c.TrackingUrl, pack.CreatedDate from  claimretail inner JOIN pack ON claimretail.PackId = pack.PackId
              inner JOIN `order` o ON pack.OrderId = o.OrderId  INNER JOIN Carrier c ON pack.CarrierCode = c.CarrierCode  where claimretail.ClaimId=?ClaimId";

        public const string SQL_CLAIMUSER_GET = @"
                        SELECT 
                            CAST(authenticationuserclaimrecipient.AuthenticationUserId AS CHAR(40)) AS Id,
                            CAST(authenticationuser.Login AS CHAR(40)) AS Label
                        FROM authenticationuserclaimrecipient
                        INNER JOIN authenticationuser 
                            ON authenticationuserclaimrecipient.AuthenticationUserId = authenticationuser.AuthenticationUserId
                        WHERE authenticationuserclaimrecipient.ClaimRecipientId = @ClaimRecipientId
                        ORDER BY Label";
    }
}
