namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public static class ParcelingQueries
    {
        public const string SQL_ORDER_BOX_INFORMATION_GET = @"SELECT 
														orderbox.OrderNumber, 
														`order`.CustomerId, 
														carrier.Name as CarrierName
														from orderbox
														inner join 
														`order` on orderbox.OrderNumber = `order`.OrderNumber
														inner join 
														carrier on `order`.CarrierCode = carrier.CarrierCode
														where 
														orderbox.BoxNumber = @BoxNumber 
														AND orderbox.State = 0
														order by 
														orderbox.OrderBoxId desc
														limit 1;
														";
        public const string SQL_BURST_GLOBAL_GET = @"select 
							  burstglobal.OrderNumber,
							  carrier.name as CarrierName,
							  carrier.CarrierCode,
							  carrier.CollectName,
							  burstglobal.CustomerId,
							  burstglobal.TemporaryPackId,
							  BurstGlobalId,
							  BurstGlobalGroupId,
							  ProcessType,
							  `order`.OrderNature,
							  `order`.Gauge
						      from 
							  burstglobal inner join `order` on `order`.CustomerId=burstglobal.CustomerId and `order`.OrderNumber=burstglobal.OrderNumber 
                              inner join carrier on carrier.CarrierCode = `order`.CarrierCode
							  left join (select customerId barcodeCustomerId, productId, productcode barcodeProductCode from product) p on burstglobal.CustomerId = p.barcodeCustomerId 
							  																											 and burstglobal.ProductCode = p.barcodeProductCode 
						      where 
						      burstglobal.WarehouseId=@WarehouseId and 
							  (productcode=@ProductCode or 
							  barcode=@ProductCode or 
							  (p.ProductId, @ProductCode) in (select ProductId, BarCode from productbarcode) or
							  externalcode=@ProductCode or 
							  barcodeinternal=@ProductCode) and 
							  state=1 and 
							  deferredpreparation=0 and 
							  doubloon=0 and 
							  LockCode=0
						      order by burstglobal.Priority desc, burstglobalid;";
        public const string SQL_RECORD_LOCK_INSERT =
    "insert into RecordLock (CustomerId, Type, Identifiant, Login, CreatedDate, Critical) values (?CustomerId, ?Type, ?Identifiant, ?Login, ?CreatedDate, ?Critical)";
        public const string SQL_PARCELLING_GET = @"select
					  orderline.ProductCode,
					  orderline.Quantity,
				      product.ProductId ,
					  product.ProductName ,
					  product.Type as ProductType , 
					  product.PictureUrl ,
					  product.BarCode , 
					  product.externalcode as ExternalCode , 
					  product.barcodeinternal as BarCodeInternal,
					  productbarcode.BarCode as ProductBarCode,
					  PickingLot.ProductLotCode , 
					  PickingLot.Quantity as PickingLotQuantity ,
					  productvariant.ProductVariantCode ,
					  productvariant.Quantity as ProductVariantQuantity
					  from 
					  orderline
					  inner join product on orderline.ProductCode = product.ProductCode and orderline.customerid = product.customerid 
					  left join PickingLot on orderline.ProductCode = PickingLot.ProductCode  AND orderline.OrderNumber = PickingLot.OrderNumber 
					  and orderline.CustomerId = PickingLot.CustomerId
					  left join productbarcode on product.ProductId = productbarcode.ProductId
					  left join productvariant on product.ProductCode = productvariant.ProductCode and product.customerid = productvariant.CustomerId
					  where 
					  orderline.OrderNumber = @OrderNumber and 
                      orderline.CustomerId = @CustomerId
					  order  by product.ProductCode asc";
        public const string SQL_PARCELLING_CUSTOMER_GET = @"select 
					  packagetype.PackageTypeCategoryId ,
					  packagetype.PackageTypeId,
					  packagetype.PackageTypeCode,
					  packagetype.Label,
					  packagetype.Comment,
					  packagetype.Weight,
					  packagetype.Volume,
					  packagetype.Length,
					  packagetype.Width,
					  packagetype.Height,
					  packagetype.PickAndPack,
					  packagetype.Default as ByDefault,
					  packagetype.Type , 
					  customer.CustomerId , 
					  customer.Name , 
					  customer.Code ,
					  customer.ImageURL
					  from 
					  packagetype 
					  inner join packagetypecustomer on packagetype.PackageTypeId = packagetypecustomer.PackageTypeId
					  inner join customer on customer.CustomerId = packagetypecustomer.CustomerId
					  where 
                      customer.CustomerId = @CustomerId";

        public const string SQL_CARRIERS_GET = @"select distinct carrier.CarrierCode, carrier.CollectName, carrier.Name
												from carrier
												join carrierservice  on carrier.CarrierCode = carrierservice.CarrierCode
												where carrierservice.CustomerId = @CustomerId
												order by carrier.Name asc;";

        public const string SQL_PACK_LATEST_GET = @"select
						pack.OrderId,
						carrier.CollectName,
						PackNumber,
						TrackingNumber,
						pack.OrderNumber,
						WeightEstablished,
						pack.InsuranceValue as Amount,
						pack.ParcelBarCode,
						pack.CarrierCode,
						pack.Login,
						pack.CreatedDate 
						from pack inner join `order` on pack.OrderId=`order`.OrderId INNER JOIN carrier  ON pack.CarrierId = carrier.CarrierId where 
						`order`.CustomerId=?CustomerId and Pack.HouseAirWaybillId is null and not `order`.StateCode IN('18', '19', '24', '25') and (Pack.MasterPackId is null or Pack.MasterPackId = 0) {0} order by PackId desc";


    }
}
