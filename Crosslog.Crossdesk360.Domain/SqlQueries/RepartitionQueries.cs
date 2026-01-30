using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public class RepartitionQueries
    {
        public const string SQL_ALL_PRODUCT_ORDER_CROSSDOCK_HAVE_PARCEL_GET =
            "select ordernumber as Value from burstdocking where CustomerId=?CustomerId and ordernumber=?OrderNumber and (state='0' or state='1')";
        
        public const string SQL_ALL_PRODUCT_ORDER_HAVE_PARCEL_GET =
           "select ordernumber  as Value from burstglobal where CustomerId=?CustomerId and ordernumber=?OrderNumber and (state='0' or state='1' or (state='2' and not preparationzoneid is null) or (state='3' and not preparationzoneid is null))";
        
        public const string SQL_MASTERPACK_NOT_DECLARED_GET =
            @"
            select 
	            masterpack.MasterPackId,
	            masterpack.CollectName,
	            masterpack.CreatedDate,
                masterpack.Height,
                masterpack.Width,
                masterpack.Length,
	            customer.Code CustomerCode,
	            pack.PackId,
	            pack.OrderNumber,
	            pack.PackNumber,
	            pack.ParcelBarCode,
                pack.TrackingNumber,
	            max(pack.SortingTime)over(partition by masterpack.MasterPackId) MaxSortingTime,
	            pack.SortingTime,
                CustomerGroup.Name CustomerGroupName 
            from 
	            masterpack left join pack on pack.masterpackid=masterpack.masterpackid 
	            left join `order` on pack.CustomerId = `order`.CustomerId
						             and pack.OrderNumber = `order`.OrderNumber
	            left join customer on pack.CustomerId = customer.CustomerId
                left join (customergroupcustomer inner join customergroup on customergroupcustomer.CustomerGroupId = customergroup.CustomerGroupId and customergroup.CustomerGroupTypeId = 2 ) on customer.CustomerId = customergroupcustomer.CustomerId
                cross join (select @MasterPackId pMasterPackId, @OrderNumber pOrderNumber, @PackNumber pPackNumber) params
            where 
	            masterpack.WarehouseId=@WarehouseId
                and masterpack.truckid is null
                and (coalesce(`order`.InstructionDocumentsBlocking,0) in (0,3))
                and exists(select 1 from carrier where carrier.CollectName = masterpack.CollectName and carrier.Type = 0)
                {0}
            order by
                masterpack.CreatedDate desc";
    }
}
