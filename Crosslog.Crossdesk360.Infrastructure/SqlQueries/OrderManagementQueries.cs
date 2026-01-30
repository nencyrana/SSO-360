using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Infrastructure.SqlQueries
{
    public class OrderManagementQueries
    {
        public const string SQL_ORDERS_INSTRUCTION_DOCUMENTAIRE_GET =
            @"select
			    data.OrderId,
			    data.CustomerId,
			    data.OrderNumber,
			    data.AuthorizationNumber,
			    data.ExternalNumber,
			    data.PostalCode,
			    data.CarrierName ,
			    data.StateCode,
			    data.InstructionDocumentsBlocking,
			    data.AuthorizationNumberPallet,
			    data.OrderGroupingId,
			    data.IsPalletized,
			    data.IsPalletizationValidated,
			    data.CountryCode,
			    data.LastName,
			    max(str_to_date(addtime(event.StateDate, event.StateTime), '%Y-%m-%d %H:%i:%s')) StateDate
		    from
			    (select 
			        `order`.OrderId,
			        `order`.CustomerId,
			        `order`.OrderNumber,
			        `order`.AuthorizationNumber,
			        `order`.CustomerNumber ExternalNumber,
			        `order`.StateCode OrderState,
			        ZipCode PostalCode,
			        carrier.Name CarrierName ,
			        concat(orderstate.Code,' - ',orderstate.Label) StateCode,
			        min(InstructionDocumentsBlocking)over(partition by coalesce(ordergrouping.OrderGroupingId,concat(`order`.OrderId,'_no'))) InstructionDocumentsBlocking,
			        ordergrouping.AuthorizationNumberPallet,
			        ordergrouping.OrderGroupingId,
			        cast(ordergrouping.IsPalletized as char(1)) IsPalletized,
			        ordergrouping.IsPalletizationValidated,
			        deliveryaddress.Country CountryCode,
			        Concat(coalesce(deliveryaddress.LastName,''), ' ', coalesce(deliveryaddress.FirstName,'')) LastName
			    from 
				    orderstate straight_join `order` on `order`.StateCode = orderstate.Code
				    inner join deliveryaddress on `order`.IndexDelivery = deliveryaddress.DeliveryAddressId
				    inner join carrier on `order`.CarrierCode = carrier.CarrierCode
				    left join ordergrouping on `order`.OrderGroupingId = ordergrouping.OrderGroupingId
			    where
				    `order`.CustomerId = @CustomerId
				    and orderstate.Code in ('102','101','116','10')
				    {0}) as data left join event on data.CustomerId = event.CustomerId
										        and data.OrderNumber = event.OrderNumber
										        and data.OrderState = event.OrderState
	        group by 
			    data.OrderId,
			    data.CustomerId,
			    data.OrderNumber,
			    data.AuthorizationNumber,
			    data.ExternalNumber,
			    data.PostalCode,
			    data.CarrierName ,
			    data.StateCode,
			    data.InstructionDocumentsBlocking,
			    data.AuthorizationNumberPallet,
			    data.OrderGroupingId,
			    data.IsPalletized,
			    data.IsPalletizationValidated,
			    data.CountryCode,
			    data.LastName";
        public const string SQL_PALLET_INSTRUCTION_DOCUMENTS_GET =
           @"select
	            Distinct
	            MasterPackId,
                PalletWeight,
                PackCount,
                min(orderdocument.OrderDocumentId)over(partition by MasterPackId,orderdocument.DocumentId) OrderDocumentId,   
                min(orderdocument.DocumentId)over(partition by MasterPackId,orderdocument.DocumentId) DocumentId,   
                IsPickupRequest,
                orderdocument.DocumentType
            from    
            (select 
                masterpack.MasterPackId,
                Sum(pack.WeightEstablished)over(partition by masterpack.MasterPackId) + coalesce(packageType.Weight,0) PalletWeight,
                Count(pack.PackId)over(partition by masterpack.MasterPackId) PackCount,
                pack.TemporaryPackId,
                `order`.CustomerId,
                `order`.OrderNumber,
                `order`.IsPickupRequest
            from 
	            `order` 
	            right join pack on `order`.CustomerId = pack.CustomerId 
						            and `order`.OrderNumber = pack.OrderNumber
	            left join masterpack on pack.MasterPackId = MasterPack.MasterPackId
                left join packagetype on masterpack.PackageTypeId = packagetype.PackageTypeId
            where
	            `order`.OrderGroupingId = @OrderGroupingId) as masterPacks 
                left join orderdocument on masterPacks.CustomerId = orderdocument.CustomerId 
								            and masterPacks.OrderNumber = orderdocument.OrderNumber
                                            and (masterPacks.TemporaryPackId = orderdocument.TemporaryPackId  {2})                                             
								            and orderdocument.DocumentType in ('{0}','{1}')";
    }
}
