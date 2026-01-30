namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public class PreparationQueries
    {
        public const string SQL_PACK_ORPHELIN_RETAIL_BRAND_GET =
           @"select 
                ParcelBarCode
            from 
                pack 
                inner join carrier on carrier.carrierid=pack.carrierid 
                inner join `order` on `order`.OrderId=Pack.OrderId 
                inner join Customer on Customer.CustomerId=Pack.CustomerId 
            where 
                pack.customerid=?CustomerId and 
                `order`.BrandCode=?BrandCode and  
                `order`.StateCode not IN ('18', '19', '24', '25') and 
                `order`.InstructionDocumentsBlocking in (0,3) and
                collectname=?CollectName and 
                (masterpackid is null or masterpackid=0) and 
                truckid is null and 
                finishpacktime is not null";
        public const string SQL_PACK_ORPHELIN_RETAIL_GET =
            @"select 
                ParcelBarCode
            from 
                pack 
                inner join carrier on carrier.carrierid=pack.carrierid 
                inner join `order` on `order`.OrderId=Pack.OrderId 
                inner join Customer on Customer.CustomerId=Pack.CustomerId 
            where 
                pack.customerid=?CustomerId and  
                `order`.StateCode not IN ('18', '19', '24', '25') and 
                `order`.InstructionDocumentsBlocking in (0,3) and
                collectname=?CollectName and 
                (masterpackid is null or masterpackid=0) and 
                truckid is null and 
                finishpacktime is not null";
        public const string SQL_DECLARE_PACKS_ON_MASTER_PACK_UPDATE =
            @"Update
                pack inner join masterpack on pack.MasterPackId = masterpack.MasterPackId
                inner join truck on masterpack.TruckId = truck.TruckId
            Set
                Pack.ParcelBarCode = null,
                Pack.DeclaredDate  =  ?DeclaredDate
            Where
                Truck.TruckId = ?TruckId 
                and Pack.ParcelBarCode is not null";
        public const string SQL_GET_BURST_ORDER_IDS= @"
             select  `Order`.OrderNumber as Label,ifnull(Pack.ParcelId,'-') as Id from burstpackretail inner join `Order` on `Order`.OrderID = burstpackretail.OrderId
                left join Pack on pack.OrderId = `order`.OrderId where burstpackid={0} ;";
        public const string SQL_RAFALE_ORDER_LIST_GET =
                            @"SELECT DISTINCT 
                    `order`.OrderNumber AS OrderNumber,
                    `order`.BrandCode AS BrandCode,
                    `order`.DeliveryDate AS DeliveryDate,
                    AppointmentDate AS AppointmentDate,
                    DocumentPrinted AS DocumentPrinted,
                    deliveryaddress.CorporateName AS CorporateName,
                    OrderDate AS OrderDate,
                    OrderTime AS OrderTime,
                    `order`.OrderId AS OrderId,
                    TotalOrder AS TotalOrder,
                    CAST(`order`.CarrierCode AS CHAR) AS CarrierCode,
                    LastName AS LastName,
                    Gauge AS Gauge,
                    CONCAT(deliveryaddress.ZipCode,' (',deliveryaddress.Country,')') AS ZipCode,
                    CAST(StateCode AS CHAR) AS StateCode,
                    `order`.LockCode AS LockCode,
                    `order`.Comment AS Comment,
                    MsgGift AS MsgGift,
                    MsgBusiness AS MsgBusiness,
                    orderstatelabel.Label AS StateLabel,
                    carrier.Name AS CarrierName
                FROM `order` 
                INNER JOIN deliveryaddress 
                    ON deliveryaddress.OrderNumber = `order`.OrderNumber 
                    AND `order`.CustomerId = deliveryaddress.CustomerId
                INNER JOIN BurstPackRetail 
                    ON burstpackretail.OrderId = `order`.OrderId
                LEFT JOIN carrier 
                    ON `order`.CarrierCode = carrier.CarrierCode
                LEFT JOIN orderstate 
                    ON `order`.StateCode = orderstate.Code
                INNER JOIN orderstatelabel 
                    ON orderstate.OrderStateId = orderstatelabel.OrderStateId
                WHERE `order`.CustomerId = @CustomerId 
                  AND BurstPackId = @RafaleId
                GROUP BY `order`.OrderNumber
                ";
        public const string SQL_ORDERCOMPOSITION_GET = @"
                    select `order`.CreatedDate,`order`.BrandCode,`order`.OrderNumber,Product.ProductCode,Product.ExternalCode as ProductExternalCode,Product.ProductName,OrderLine.Quantity,carrier.Name as CarrierServiceName, EuropeanUnion, carrier.CarrierCode from `order` 
                    inner join OrderLine on `order`.OrderId=OrderLine.OrderId 
                    inner join Product on OrderLine.ProductCode = product.ProductCode and orderline.CustomerId = product.CustomerId 
                    inner join carrier  on Carrier.CarrierCode  = `order`.CarrierCode  
                    inner Join deliveryaddress on deliveryaddress.CustomerId = `order`.CustomerId and deliveryaddress.OrderNumber = `order`.OrderNumber
                    inner join Country on Country.Code = deliveryaddress.Country
                    where `order`.CustomerId = {0} and StateCode = '101' and LockCode = '0' and Gauge <> 0 and Product.Type = 'P' order by CreatedDate ; 
        ";
        public const string SQL_BURST_HISTORY_GET = @"
                    select  Login, burstpack.CreatedDate, burstpack.burstpackid as BurstId, count(1) as PackCount from burstpack inner join AuthenticationUser on burstpack.AuthenticationUserId = authenticationuser.AuthenticationUserId
                    inner join burstpackretail on burstpack.BurstPackId = burstpackretail.BurstPackId where CustomerId={0}
                    group by  Login, burstpack.CreatedDate, burstpack.burstpackid  order by burstpack.burstpackid desc Limit 100;
                    ";
        public const string SQL_UNDECLARED_PACK_GET = @"
                         select 
                             carrier.CollectName as Label, 
                             CAST(Count(1) as CHAR(50)) as Id
                         from 
                             pack
                         straight_join `order` on pack.OrderId=`order`.OrderId 
                         INNER JOIN carrier  ON pack.CarrierId = carrier.CarrierId
                         inner join orderstate on `order`.StateCode = orderstate.Code
                         where
                         `pack`.CustomerId= {0}                                 
                         and orderstate.code not IN('18', '19', '24', '25') 
                         and(Pack.MasterPackId is null  or Pack.MasterPackId = 0) Group by carrier.CollectName ;
                         ";
        public const string SQL_LATEST_CN23_GET = @"
                         select   orderdocument.OrderNumber as Label,DocumentId as Id,TrackingNumber as Information from orderdocument
                         inner join `order` on `order`.OrderNumber = orderdocument.OrderNumber and orderdocument.customerid = `order`.customerid and `order`.CustomerId = {0}
                         inner join Pack on `order`.OrderId = pack.OrderId
                         where   DocumentType='CN23' and StateCode='102' order by OrderDocumentId Desc  
                         ";
    }
}
