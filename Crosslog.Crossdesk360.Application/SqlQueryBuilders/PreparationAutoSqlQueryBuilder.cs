namespace Crosslog.Crossdesk360.Application.SqlQueryBuilders
{
    public static class PreparationAutoSqlQueryBuilder
    {
        public const string SQL_EVENTSTOCK_FOR_BURST_CREATE =
            @"insert into stockevent 
	            (MovementCode, 
	            ProductCode, 
	            Date, 
	            Time, 
	            Login, 
	            QuantityStock, 
	            QuantityMovement, 
	            Comment,
	            LocationNumber, 
	            LocationNumberTarget, 
	            MovementId, 
	            CustomerId, 
	            SupplierArrivalRetailId, 
	            QuantityVariant, 
	            SupplierArrivalRetailDate)
            select 		
		            MovementCode,
		            ProductCode,
		            EventDate,
		            EventTime,
		            Login,
		            greatest(Quantity - Quantitycumul, 0) QuantityStock,
                    QuantityMovement,
		            comment,
		            LocationNumber,
                    LocationNumberTarget,
		            OrderNumber,
		            CustomerId,
		            SupplierArrivalRetailId,
		            QuantityVariant,
		            SupplierArrivalRetailDate
            from        
	            (select
		            '30' MovementCode,
		            Product.ProductCode,
		            @EventDate EventDate,
		            @EventTime EventTime,
		            @Login Login,
		            Product.Quantity,    
	                sum(burstretail.Quantity)over(partition by burstretail.CustomerId, burstretail.ProductCode order by BurstRetailId) Quantitycumul,
		            burstretail.Quantity QuantityMovement,
		            '' comment,
		            location.Code LocationNumber,
                    '' LocationNumberTarget,
		            burstretail.OrderNumber,
		            Product.CustomerId,
		            '' SupplierArrivalRetailId,
		            1 QuantityVariant,
		            null SupplierArrivalRetailDate
	            from
		            product	
		            inner join burstretail on burstretail.CustomerId = product.CustomerId
								              and burstretail.ProductCode = product.ProductCode
		            inner join location on burstretail.LocationId = location.LocationId
	            where
		            burstretail.BurstId = @BurstId order by burstretail.BurstRetailId )sub";

        public const string SQL_LOCATION_RETREIVE_RESERVED_QUANTITY_BULK_UPDATE =
            @"update 
	            location 
                inner join (select 
					            burstretail.BurstId,
					            burstretail.LocationId,
					            sum(coalesce(burstretail.Quantity,0)) Quantity
				            from
					            burstretail
				            where
					            burstretail.BurstId = @BurstId
				            group by 
					            burstretail.LocationId)burstretail  on burstretail.LocationId = location.LocationId
            set 
	            location.ProductCode = case greatest(location.Quantity - burstretail.Quantity,0) when 0 then null else location.ProductCode end,
                location.ProductLotId = case greatest(location.Quantity - burstretail.Quantity,0) when 0 then null else location.ProductLotId end,
                location.ProductVariantId = case greatest(location.Quantity - burstretail.Quantity,0) when 0 then null else location.ProductVariantId end,
                location.CustomsDeclarationId = case greatest(location.Quantity - burstretail.Quantity,0) when 0 then null else location.CustomsDeclarationId end,
                location.CustomsClearanceId = case greatest(location.Quantity - burstretail.Quantity,0) when 0 then null else location.CustomsClearanceId end,    
	            location.ReservedQuantity = case greatest(location.Quantity - burstretail.Quantity,0) when 0 then 0 else location.ReservedQuantity - burstretail.Quantity end,
                location.Quantity = greatest(location.Quantity - burstretail.Quantity,0),
                location.Full = 0
            where 
	            burstretail.BurstId = @BurstId";

        public const string SQL_PRODUCTS_NEEDING_RESTOCK_FOR_BURST_GET =
            @"select
	                    CustomerId,
	                    ProductCode
                    from    
                    (select 
	                    product.CustomerId,
                        product.ProductCode,
                        product.ResupplyThreshold,
                        restock.RestockId,
                        sum(case location.reserve when 0 then coalesce(greatest(location.Quantity,0),0) - coalesce(greatest(location.ReservedQuantity,0),0) else 0 end) SumAvailableQuantitiesReservedOnPickingLocations,
                        sum(case location.reserve when 1 then coalesce(greatest(location.Quantity,0),0) else 0 end) SumQuantitiesReserveLocations
                    from 
	                    burstretail 
                        inner join product on burstretail.CustomerId = product.CustomerId
						                      and burstretail.ProductCode = product.ProductCode
                        inner join location on product.CustomerId = location.CustomerId
						                       and product.ProductCode = location.ProductCode
	                    left join (select 
					                    max(restock.RestockId) RestockId,
					                    restock.CustomerId,
                                        restock.ProductCode
			                       from
					                    restock
			                       where
					                    restock.State = 0
					                    and restock.CustomerId = (select 
													                    burst.CustomerId 
											                      from 
													                    burst 
											                      where 
													                    burst.BurstId = @BurstId )
                                  group by														
					                    restock.CustomerId,
                                        restock.ProductCode) restock on restock.CustomerId = product.CustomerId
													                    and restock.ProductCode = product.ProductCode
                    where
	                    burstretail.BurstId = @BurstId
                        and product.ResupplyThreshold > 0
                        and restock.RestockId is null 
                    group by 
	                    product.CustomerId,
                        product.ProductCode
                    having
	                    product.ResupplyThreshold >= SumAvailableQuantitiesReservedOnPickingLocations
                        and SumQuantitiesReserveLocations > 0)Products";

        public const string SQL_ORDERS_PICKING_AND_SORTING_DATES_BY_BURST_UPDATE =
            @"update 
                `order` 
                inner join (select 
                                distinct
					            burstretail.BurstId,
					            burstretail.CustomerId,
					            burstretail.OrderNumber
				            from
					            burstretail
				            where
					            burstretail.BurstId = @BurstId)burstretail on burstretail.CustomerId = `order`.CustomerId
															            and burstretail.OrderNumber = `order`.OrderNumber
            set 
                 `order`.PickingDate = @PickingDate,
                 `order`.SortDate = @PickingDate
            where
                burstretail.BurstId = @BurstId";

        public const string SQL_REMOVESTOCK_RESERVED_PRODUCT_BY_BURST_UPDATE =
            @"update 
	            product 
                inner join (select 
					            burstretail.BurstId,
					            burstretail.CustomerId,
					            burstretail.ProductCode,
					            sum(coalesce(burstretail.Quantity, 0)) Quantity
				            from
					            burstretail
				            where
					            burstretail.BurstId = @BurstId
				            group by 
					            burstretail.BurstId,
					            burstretail.CustomerId,
					            burstretail.ProductCode)burstretail  on burstretail.CustomerId = product.CustomerId
															            and burstretail.ProductCode = product.ProductCode
            set 
	            product.Quantity = greatest(product.Quantity - burstretail.Quantity, 0),
                product.ReservedQuantity = greatest(product.ReservedQuantity - burstretail.Quantity, 0),
                product.LastPickingDate = @LastPickingDate
            where 
	            burstretail.BurstId = @BurstId";

        public const string SQL_ORDER_BOXES_FOR_BURST_CREATE =
            @"insert into
	                    orderbox(BoxNumber, CustomerId, OrderNumber, CreatedDate, State, ControlState)
                    select 
                        distinct
	                    concat(@PrefixBoxNumber, burstretail.OrderNumber) BoxNumber, 
                        burstretail.CustomerId, 
                        burstretail.OrderNumber, 
                        @CreatedDate CreatedDate, 
                        0 State, 
                        0 ControlState 
                    from 
	                    burstretail 
                    where 
	                    burstretail.BurstId = @BurstId";

        public const string SQL_BURST_RETAIL_PICKED_AND_SORTED_QUANTITIES_UPDATE =
            @"update 
                burstretail 
            set 
                PickedQuantity = Quantity, 
                SortedQuantity = Quantity, 
                PickingTime = @PickingTime, 
                SortingTime = @PickingTime, 
                PickingLogin = @Login, 
                SortingLogin = @Login 
            where 
                BurstId = @BurstId";

        public const string SQL_QUANTITY_PICKED_SORTED_BURST_UPDATE =
            "update burstretail set PickedQuantity = PickedQuantity + ?Quantity, SortedQuantity = SortedQuantity + ?Quantity, PickingTime=?PickingTime, SortingTime=?PickingTime, PickingLogin=?PickingLogin, SortingLogin=?PickingLogin " +
            "where BurstId=?BurstId and ProductCode=?ProductCode and OrderNumber=?OrderNumber and LocationId=?LocationId and PickingBlocked=0";
    }
}
