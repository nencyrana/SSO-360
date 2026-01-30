using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public static class OrderQueries
    {
        public const string SQL_ORDER_RETAIL_GET = @"
                    SELECT 
                    IFNULL(`order`.LockCode, 0) AS LockCode,
                    IFNULL(`order`.CustomerId, 0) AS CustomerId,
                    IFNULL(`order`.OrderId, 0) AS OrderId,
                    IFNULL(`order`.PickupPointPassword, '') AS PickupPointPassword,
                    IFNULL(`order`.ExternalNumber, '') AS ExternalNumber,
                    IFNULL(`order`.CarrierCode, '') AS CarrierCode,
                    IFNULL(`order`.ServiceCode, '') AS ServiceCode,
                    IFNULL(`order`.OrderNumber, '') AS OrderNumber,
                    IFNULL(`order`.OrderNumberMother, '') AS OrderNumberMother,
                    IFNULL(`order`.StateCode, '') AS StateCode,
                    IFNULL(`order`.BrandCode, '') AS BrandCode,
                    IFNULL(`brand`.BrandId, 0) AS BrandId,
                    IFNULL(`order`.Language, '') AS Language,
                    IFNULL(`order`.CustomerNumber, '') AS FinalCustomerNumber,
                    IFNULL(`order`.OrderDate, '0001-01-01') AS OrderDate,
                    IFNULL(`order`.OrderNature, '') AS Nature,
                    IFNULL(`order`.Priority, 0) AS Priority,
                    IFNULL(`order`.ShippingBillTypeCode, '') AS ShippingBillTypeCode,

                    IFNULL(`order`.TotalItems, 0) AS TotalItems,
                    IFNULL(`order`.TotalOrder, 0) AS TotalOrder,
                    IFNULL(`order`.CodAmount, 0) AS CodAmount,
                    IFNULL(`order`.BillType, '') AS BillType,
                    IFNULL(`order`.ShippingBillTypeCode, '') AS DdpFlag,
                    IFNULL(`order`.CarrierTvaCode, 0) AS CarrierTvaCode,
                    IFNULL(TaxRate.DefaultRate, 0) AS ShipmentPriceTaxRate,
                    IFNULL(`order`.Currency, '') AS Currency,
                    IFNULL(`order`.CustomerBillNumber, 0) AS CustomerBillNumber,
                    IFNULL(`order`.Discount, 0) AS Discount,
                    IFNULL(`order`.DiscountTvaCode, '') AS DiscountTvaCode,
                    IFNULL(`order`.ShipmentPrice, 0) AS ShipmentPrice,
                    IFNULL(`order`.TotalItemsDiscount, 0) AS TotalItemsDiscount,
                    IFNULL(`order`.TotalWeee, 0) AS TotalWeee,

                    IFNULL(`order`.MsgBusiness, '') AS CommercialMessage,
                    IFNULL(`order`.MsgGift, '') AS GiftMessage,
                    IFNULL(`order`.GiftFlag, '') AS GiftFlag,
                    IFNULL(`order`.GiftPackagingInstructionId, 0) AS GiftPackageType,
                    IFNULL(`order`.PackagingInstructionId, 0) AS PackagingInstructionId,

                    IFNULL(deliveryaddress.Address1, '') AS Address1,
                    IFNULL(deliveryaddress.City, '') AS City,
                    IFNULL(deliveryaddress.Email, '') AS Email,
                    IFNULL(deliveryaddress.FirstName, '') AS FirstName,
                    IFNULL(deliveryaddress.LastName, '') AS LastName,
                    IFNULL(deliveryaddress.MobilePhone, '') AS MobilePhone,
                    IFNULL(deliveryaddress.Phone1, '') AS Phone1,
                    IFNULL(deliveryaddress.ZipCode, '') AS ZipCode,
                    IFNULL(deliveryaddress.Country, '') AS Country,
                    IFNULL(deliveryaddress.Province, '') AS Province,
                    IFNULL(deliveryaddress.Comments, '') AS Comments,
                    IFNULL(deliveryaddress.IdentityCardNumber, '') AS IdentityCardNumber,
                    IFNULL(deliveryaddress.Siret, '') AS Siret,
                    IFNULL(deliveryaddress.CorporateName, '') AS CorporateName,
                    IFNULL(`order`.Gauge, 0) AS Gauge,
                    IFNULL(deliveryaddress.PickupPointNumber, '') AS PickupPointNumber,

                    IFNULL(`order`.AppointmentDate, NULL) AS AppointmentDate,
                    IFNULL(`order`.DeliveryDate, '0001-01-01') AS DeliveryDate,
                    IFNULL(`order`.CarrierOptionCode, '') AS CarrierOptionCode,
                    IFNULL(`order`.RunLogisticDate, NULL) AS RunLogisticDate,
                    IFNULL(`order`.RunLogisticPriority, NULL) AS RunLogisticPriority,

                    IFNULL(`order`.AuthorizationNumber, '') AS AuthorizationNumber,
                    IFNULL(`ordergrouping`.AuthorizationNumberPallet, '') AS AuthorizationNumberPallet,
                    IFNULL(`order`.SaleCode, '') AS SaleCode,
                    IFNULL(carrier.Name, '') AS CarrierName,
                    IFNULL(orderstate.Label, '') AS StateText

                FROM `order` 
                    INNER JOIN deliveryaddress ON deliveryaddress.OrderNumber = `order`.OrderNumber 
                        AND deliveryaddress.CustomerId = `order`.CustomerId 
                    INNER JOIN TaxRate ON TaxRate.Code = `order`.CarrierTvaCode
                    INNER JOIN Brand ON Brand.Code = `order`.BrandCode 
                        AND Brand.CustomerId = `order`.CustomerId  
                    LEFT JOIN ordergrouping ON `order`.OrderGroupingId = ordergrouping.OrderGroupingId
                    LEFT JOIN orderstate on  `order`.StateCode = orderstate.Code
                    LEFT JOIN carrier on  `order`.CarrierCode = carrier.CarrierCode
                where order.CustomerId=?CustomerId and order.OrderNumber=?OrderNumber";

        public const string SQL_ORDER_LINE_GLOBAL_GET = @"
            SELECT 
                  OrderLine.OrderLineId, 
                  OrderLine.ProductId,
                  OrderLine.ProductCode AS Code,
                  product.BarCode,
                  Product.Type AS ProductType,
                  OrderLine.ProductName AS Label,
                  product.ExternalCode,
                  OrderLine.UnitPriceTTC,
                  OrderLine.DiscountedUnitPriceTTC,
                  product.Weight AS UnitWeight,
                  product.SerialNumber AS Serial, 
                  product.LotManaged,
                  product.CustomsNomenclature,
                  productnature.Label AS Nature,
                  OrderLine.CodeTVA,
                  TaxRate.DefaultRate AS TvaRate,
                  product.OriginCountry, 
                  OrderLine.InitialQuantity,
                  OrderLine.SentQuantity,
                  (OrderLine.Quantity - OrderLine.BundleQuantity) AS quantity,
                  (OrderLine.ReturnQuantity + OrderLine.RubbishQuantity) AS ReturnQuantity,
                  (OrderLine.UnitPriceTTC * (OrderLine.Quantity - OrderLine.BundleQuantity)) AS Price,
                  OrderLine.Instruction,  
                 Case When OrderLine.CurrentQuantity> (OrderLine.Quantity - OrderLine.BundleQuantity)
	                then (OrderLine.Quantity - OrderLine.BundleQuantity)
                    else OrderLine.CurrentQuantity
                    end as reservedQuantity

                FROM OrderLine 
                INNER JOIN product ON OrderLine.ProductId = product.ProductId 
                LEFT JOIN productnature ON product.Nature = productnature.Code 
                INNER JOIN TaxRate ON TaxRate.Code = OrderLine.CodeTVA 
                WHERE OrderLine.CustomerId =?CustomerId 
                  AND OrderLine.OrderNumber =?OrderNumber
                  AND ((OrderLine.Quantity - OrderLine.BundleQuantity) + OrderLine.ReturnQuantity) > 0;
            ";

        public const string SQL_ORDER_EVENT_GET = @"
                    SELECT 
                    e.EventId AS Id,
                    COALESCE(e.Code, '') AS Code,
                    COALESCE(e.OrderNumber, '') AS OrderNumber,
                    CAST(CONCAT(e.StateDate, ' ', e.StateTime) AS DATETIME) AS `Date`,
                    COALESCE(e.OrderState, '') AS State,
                    COALESCE(os.GlobalCode, '') AS StateGlobal,
                    COALESCE(osl.Label, '') AS LabelState,
                    COALESCE(e.Comment, '') AS Comment,
                    COALESCE(e.OperatorLogin, '') AS Login,
                    COALESCE(e.NotificationSms, 0) AS NotificationSms,
                    COALESCE(e.NotificationMail, 0) AS NotificationEmail,
                    COALESCE(e.LockCode, '0') AS LockCode
                FROM 
                    `event` e
                INNER JOIN 
                    OrderState os ON os.Code = e.OrderState
                INNER JOIN 
                    OrderStateLabel osl ON os.OrderStateId = osl.OrderStateId
                WHERE 
                    e.CustomerId =?CustomerId 
                    AND e.OrderNumber = ?OrderNumber 
                    AND osl.LanguageId = ?LanguageId
                ORDER BY 
                    e.EventId DESC";

        public const string SQL_ORDER_LITIGE_GET = @"
            select Claim.CreatedDate,
            Claim.Login,
            ClaimState.Label as State,
            Claim.Comment,
            Claim.PackNumber,
            Claim.UpdatedDate,
            Claim.ClaimNumber as Number,       
            Claim.ClaimId from Claim inner join ClaimState on ClaimState.Code=Claim.StateCode where CustomerId=?CustomerId and OrderNumber=?OrderNumber";

        public const string SQL_ORDER_PACK_GET = @"
             SELECT 
                Pack.PackNumber,
                Pack.WeightEstablished AS Poids,
                Pack.PackStateCodeExternal AS State,
                Pack.TrackingNumber,
                Pack.CarrierCode,
                Pack.CarrierWeight,
                Carrier.Name as CarrierName,
                Carrier.TrackingUrl,
                Pack.ParcelBarCode,
                Pack.InsuranceValue,
                Pack.MasterPackId,
                MasterPack.TruckId,
                Pack.HouseAirWaybillId,
                HouseAirWaybill.Code AS HouseAirWaybillCode,
                Pack.CustomsState,
                COALESCE(Pack.CarrierWeight, 0) AS PoidsTransporteur,
                PackState.Label AS PackStateLabel,
                Pack.PackageInformation1 AS PackInformation1,
                Pack.PackageInformation2 AS PackInformation2,
                Pack.PackageInformation3 AS PackInformation3,
                IFNULL(Pack.PackId, 0) AS PackId,
                Pack.CreatedDate AS ShippingDate,
                Pack.CarrierCode AS ShippingMode,
                Carrier.Name AS ShippingName

            FROM 
                Pack
                LEFT JOIN MasterPack ON MasterPack.MasterPackId = Pack.MasterPackId
                LEFT JOIN HouseAirWaybill ON Pack.HouseAirWaybillId = HouseAirWaybill.HouseAirWaybillId
                LEFT JOIN PackState ON Pack.PackStateId = PackState.PackStateId
                INNER JOIN Carrier ON Carrier.CarrierId = Pack.CarrierId

            WHERE 
                Pack.OrderNumber = ?OrderNumber
                AND Pack.CustomerId = ?CustomerId

            ORDER BY 
                Pack.PackId
             ";

        public const string SQL_LINKED_ORDERS_GET = @"
            SELECT 
            `order`.OrderId AS OrderId,  
            `order`.CustomerId AS CustomerId, 
            `order`.OrderNumber AS OrderNumber, 
            `order`.OrderNumberMother AS OrderNumberMother, 
            carrier.Name AS CarrierName, 
            `order`.CarrierCode AS CarrierCode, 
            `order`.StateCode AS StateCode, 
            `order`.OrderDate AS OrderDate, 
            `order`.BrandCode AS BrandCode, 
            brand.Label AS BrandName, 
            deliveryaddress.LastName AS LastName, 
            deliveryaddress.ZipCode AS ZipCode, 
            deliveryaddress.City AS City, 
            deliveryaddress.Country AS Country,
            OrderState.Label AS StateText

        FROM `order`
        LEFT JOIN language 
            ON `order`.Language = language.Code
        LEFT JOIN OrderState 
            ON OrderState.Code = `order`.StateCode
        LEFT JOIN carrier 
            ON carrier.CarrierCode = `order`.CarrierCode
        LEFT JOIN Brand 
            ON `order`.CustomerId = brand.CustomerId 
            AND `order`.BrandCode = brand.Code 
            AND brand.LanguageId = language.LanguageId
        INNER JOIN deliveryaddress 
            ON deliveryaddress.CustomerId = `order`.CustomerId 
            AND deliveryaddress.OrderNumber = `order`.OrderNumber
        WHERE 
            `order`.CustomerId = ?CustomerId 
            AND `order`.OrderNumberMother = ?OrderNumberMother 
            AND `order`.OrderNumber = ?OrderNumber;
";

        public const string SQL_LOGISTIC_PROCEDURES_GET = @"
                select 
	            distinct logisticprocedure.Code, logisticprocedure.Label, logisticprocedure.Description, logisticproceduretype.Label Type
            from 
	            orderlogisticprocedure inner join logisticprocedure on orderlogisticprocedure.LogisticProcedureId = logisticprocedure.LogisticProcedureId
	            inner join logisticproceduretype on logisticprocedure.logisticproceduretypeId = logisticproceduretype.logisticproceduretypeId
                inner join `order` on orderlogisticprocedure.OrderId = `order`.OrderId
            where
	            `order`.CustomerId = @CustomerId
                and `order`.OrderNumber = @OrderNumber
            order by
	            orderlogisticprocedure.OrderLogisticProcedureId";
        public const string SQL_BRAND_CODE_PARAMETER_GET =
            @"select * from brand
            inner join brandorderparameter on brandorderparameter.BrandId= brand.BrandId
            where ParameterName='{0}' and ParameterValue = '{1}' and CustomerId = {2} and BrandIdSource= {3}";
        public const string SQL_PRODUCT_GET =
          "SELECT Product.*, TaxRate.DefaultRate AS Value FROM Product LEFT JOIN TaxRate ON Product.TvaCode = TaxRate.Code WHERE CustomerId = @CustomerId AND ProductCode = @ProductCode";


        public const string SQL_HAS_PRODUCTS_LOT_GET =
            @"select 
	            product.ProductId
            from 
	            product left join location on product.CustomerId = location.CustomerId 
								                and product.ProductCode = location.ProductCode
                left join orderinggroup on product.CustomerId = orderinggroup.CustomerId 
							                and product.ProductCode = orderinggroup.ProductCode
                                            and (quantitypicking > 0 or quantityreserve > 0 or quantityrebut > 0 or quantitytransfert > 0)
            where
	            product.CustomerId = ?CustomerId and product.ProductCode = ?ProductCode 
                and (trim(orderinggroup.ProductLotCode)<>'' or location.productLotId is not null)";
        public const string SQL_PRODUCTS_LOTS_AVAILABLE_GET =
            @"select Product.ProductCode, Product.ProductName, ProductLot.ProductLotId, ProductLotCode,ExpiredDate, sum(location.Quantity - location.ReservedQuantity) as AvailableQuantity from ProductLot 
            inner join location on location.CustomerId = productlot.CustomerId and location.ProductLotId = productlot.ProductLotId 
            inner join product on product.CustomerId = productlot.CustomerId and product.ProductCode = ProductLot.ProductCode
            where ProductLot.CustomerId = @CustomerId and Product.ProductId = @ProductId
            Group by  Product.ProductCode,Product.ProductName,ProductLotId,ProductLotCode ,expiredDate";
        public const string SQL_PRODUCT_LOT_RESERVED_QUANTITY_GET =
           @"select sum(OrderLineLot.Quantity) as Value from OrderLineLot 
            inner join OrderLine on OrderLine.OrderLineId = OrderLineLot.OrderLineId 
            inner join `Order` on `Order`.OrderId = OrderLine.OrderId 
            where `Order`.CustomerId = @customerId and (`Order`.StateCode = '10' or `Order`.StateCode = '116') and OrderLineLot.ProductLotId = @productLotId
            ";
        public const string SQL_BUNDLE_RETAIL_GET =
            @"select ProductBundle.*, Product.ProductId, Product.ProductName, Product.TvaCode, Product.UnitPriceIncludingTva from ProductBundle
            inner join Product on Product.CustomerId=?CustomerId and Product.ProductCode=ProductBundle.ProductCode
            where ProductBundle.CustomerId=?CustomerId and Code=?Code";
        public const string SQL_CARRIER_CODE_GET =
    "select CarrierCode from CarrierService where CustomerId=?CustomerId and Code=?Code and CountryCode=?CountryCode and LowerWeight <= ?ProductsWeight and UpperWeight >= ?ProductsWeight and LowerAmount <= ?ProductsAmount and UpperAmount >= ?ProductsAmount and (LowerZip <= ?ZipCode or LowerZip = '!') and (UpperZip >= ?ZipCode or UpperZip = '!') and (PhoneFlag is null or PhoneFlag=?PhoneFlag) and (ProductNatureId is null or ProductNatureId=?ProductNatureId) and (OrderNatureId is null or OrderNatureId=?OrderNatureId) and (BrandId is null or BrandId=?BrandId) order by Score desc";

        public const string SQL_CARRIER_CODE_VALIDATE_GET = "SELECT CarrierCode AS Value FROM CarrierService WHERE CustomerId = ?CustomerId AND CarrierCode = ?Code AND CountryCode = ?CountryCode AND LowerWeight <= ?ProductsWeight AND UpperWeight >= ?ProductsWeight AND LowerAmount <= ?ProductsAmount AND UpperAmount >= ?ProductsAmount AND (LowerZip <= ?ZipCode OR LowerZip = '!') AND (UpperZip >= ?ZipCode OR UpperZip = '!') AND (PhoneFlag IS NULL OR PhoneFlag = ?PhoneFlag) AND (ProductNatureId IS NULL OR ProductNatureId = ?ProductNatureId) AND (OrderNatureId IS NULL OR OrderNatureId = ?OrderNatureId) AND (BrandId IS NULL OR BrandId = ?BrandId)";
        public const string SQL_CLAIMOPENED_GET =
      @"Select Claim.ClaimId AS Value
         from Claim inner join ClaimState 
         on Claim.StateCode=ClaimState.Code
         where CustomerId=?CustomerId and OrderNumber=?OrderNumber and ClaimState.TreatmentCode<>'CLO' and ClaimState.TreatmentCode<>'OLD'";
        public const string SQL_LITIGE_CREATE =
   " insert into claim (CustomerId, OrderNumber, NatureCode, StateCode, Comment, login, CreatedDate, ClaimRecipientId, ExternalReference) " +
   " VALUES (?CustomerId, ?OrderNumber, ?LitigeCode, ?StateCode, ?Comment, ?Login, NOW(), ?ClaimRecipientId, ?ExternalReference); " +
   " SELECT LAST_INSERT_ID();";
        public const string SQL_EVENTLITIGE_CREATE = @"
         insert into claimevent 
         (CustomerId, ClaimId, StateCode, Login, Comment, EventDate, UpdatedDate, OriginOrderStateCode,EmailSender) 
         values 
         (?CustomerId, ?LitigeNumber, ?State, ?Login, ?Comment, ?Date, ?Date,?OrderState,?EmailSender)
         ";
        public const string SQL_BOX_USED_FOR_OTHER_ORDERS_GET =
           @"select 
                1 OrderBoxId 
            where
                 exists(
                 select 
				    orderbox.OrderBoxId
                from
                    orderbox use index(idx_orderbox_BoxNumber_State)
                where
                    orderbox.BoxNumber in (select 
											    orderbox.BoxNumber 
									      from 
											    orderbox 
									      where 
											    orderbox.CustomerId = @CustomerId
											    and orderbox.OrderNumber = @OrderNumber)
                    and (orderbox.CustomerId,orderbox.OrderNumber) not in((@CustomerId,@OrderNumber))
                    and orderbox.State not in (1) limit 1)                
                or
                    exists (select 
					    1
				    from
					    sortinglocation
				    where
					    sortinglocation.BoxNumber in (select 
											    orderbox.BoxNumber 
									      from 
											    orderbox 
									      where 
											    orderbox.CustomerId = @CustomerId
											    and orderbox.OrderNumber = @OrderNumber) 
					                            and (coalesce(sortinglocation.CustomerId,-1) <> @CustomerId 
                                                      or coalesce(sortinglocation.OrderNumber, '') <> @OrderNumber
                                                    ) limit 1)";
        public const string SQL_PRODUCT_LOTS_IN_PACKS_OF_AN_ORDER_GET =
            @"select 
                productlot.ProductLotId,
                productlot.ProductLotCode,
                productlot.ExpiredDate,
                productlot.CustomerId,
                productlot.ProductCode,
                productlot.ReceiptQuantity,
                productlot.ReceiptReserveQuantity,
                productlot.ReceiptRebutQuantity,
                productlot.ReceiptTransfertQuantity,
                productlot.ExpiredQuantity
             from 
	            pack 
                inner join packretail on pack.CustomerId = packretail.CustomerId
						                 and pack.PackNumber = packretail.PackNumber                        
                inner join packretaillot on packretail.PackRetailId = packretaillot.PackRetailId                                              
                inner join productlot on pack.CustomerId = productlot.CustomerId
							             and packretail.ProductCode = productlot.ProductCode
                                         and packretaillot.ProductLotCode = productlot.ProductLotCode
            where
	            pack.CustomerId = @CustomerId
	            and pack.OrderNumber = @OrderNumber";
        public const string SQL_STOCK_SUPPORT_CREATE =
           @"insert into 
                stocksupport(StockSupportTypeId,StockSupportStateId,CreatedLogin,Deleted,LastModifLogin)
            values{0};
            select 
	            StockSupportId,
	            StockSupportTypeId,
                StockSupportStateId,
                CreatedDate,
                CreatedLogin,
                Deleted,
                LastModifLogin,
                LastModifDate
            from
	            stocksupport
            where
	            StockSupportId between	LAST_INSERT_ID() and (LAST_INSERT_ID() + ROW_COUNT() - 1)";
        public const string SQL_EXISTING_STOCK_SUPPORT_PRODUCT_GET =
            @"SELECT 
                StockSupportProductId,
                StockSupportId, 
                ProductId, 
                ProductLotId,
                Quantity, 
                Deleted, 
                UniqueIdentifier
            FROM 
                StockSupportProduct
            WHERE 
                StockSupportId = @StockSupportId AND 
                ProductId = @ProductId AND 
                Deleted = 0 {0} {1}";
        public const string SQL_CARRIERSRETURN_GET =
           @"select carrier.carriercode as Id,carrier.name as Label,CAST(type AS CHAR) as Information
                from carrierservice
                inner join Carrier on carrier.CarrierCode = carrierservice.CarrierCode
                Where PackReturn=1 and CustomerId=@CustomerId and CountryCode = @CountryCode";
        public const string SQL_CARRIER_CODE_GET_FORCED =
            "select CarrierCode from CarrierService where CarrierCode=?CarrierCode and CustomerId=?CustomerId and Code=?Code and CountryCode=?CountryCode and LowerWeight <= ?ProductsWeight and UpperWeight >= ?ProductsWeight and LowerAmount <= ?ProductsAmount and UpperAmount >= ?ProductsAmount and (LowerZip <= ?ZipCode or LowerZip = '!') and (UpperZip >= ?ZipCode or UpperZip = '!') and (PhoneFlag is null or PhoneFlag=?PhoneFlag) and (ProductNatureId is null or ProductNatureId=?ProductNatureId) and (OrderNatureId is null or OrderNatureId=?OrderNatureId) and (BrandId is null or BrandId=?BrandId) order by Score desc";

        public static SqlBuilder GetGlobalOrderSearchByOrderNumberSQL(string orderNumber)
        {
            var builder = SqlBuilder.From<Customer>()
                          .Join<Customer, Order>(JoinType.Inner, (c, o) => c.CustomerId == o.CustomerId)
                          .Join<Order, OrderState>(JoinType.Inner, (o, os) => o.StateCode == os.Code)
                          .Where<Order>(x => x.OrderNumber == orderNumber)
                          .Where<Customer>(x => x.IsActive == 1)
                          .SelectField<Customer>(x => x.CustomerId)
                          .SelectField<Customer>(x => x.Name, "CustomerName")
                          .SelectField<Customer>(x => x.Code, "CustomerCode")
                          .SelectField<Order>(x => x.CreatedDate, "OrderDate")
                          .SelectField<Order>(x => x.OrderNumber)
                          .SelectField<OrderState>(x => x.Label, "OrderState")
                          .OrderBy("`Order`.CreatedDate desc");

            return builder;
        }

        public static SqlBuilder GetGlobalOrderSearchByTrackingNumberSQL(string trackingNumber)
        {
            var builder = SqlBuilder.From<Pack>()
                          .Join<Pack, Order>(JoinType.Inner, (p, o) => p.OrderId == o.OrderId)
                          .Join<Order, Customer>(JoinType.Inner, (o, c) => c.CustomerId == o.CustomerId)
                          .Join<Order, OrderState>(JoinType.Inner, (o, os) => o.StateCode == os.Code)
                          .Where<Pack>(x => x.TrackingNumber == trackingNumber)
                          .SelectField<Customer>(x => x.CustomerId)
                          .SelectField<Customer>(x => x.Name, "CustomerName")
                          .SelectField<Customer>(x => x.Code, "CustomerCode")
                          .SelectField<Order>(x => x.CreatedDate, "OrderDate")
                          .SelectField<Order>(x => x.OrderNumber)
                          .SelectField<OrderState>(x => x.Label, "OrderState")
                          .OrderBy("`Order`.CreatedDate desc");

            return builder;
        }
    }
}