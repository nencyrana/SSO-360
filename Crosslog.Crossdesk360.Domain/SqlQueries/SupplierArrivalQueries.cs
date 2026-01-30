namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public static class SupplierArrivalQueries
    {
        public const string SQL_CHECK_ARRIVAL_IN_PROBLEM_GET = @"select
               SupplierArrival.SupplierArrivalId,
               SupplierArrivalRetail.SupplierArrivalRetailId RetailId,
               supplierarrival.CustomerId,
               customer.Name CustomerName,
               LastMessage Comment,
               SupplierName,
               ActionDate,
               AppointmentDate,
               PaletteCount,
               supplierarrival.WarehouseId,
               PackCount,
               supplierarrivalretail.State,
	            group_concat(distinct CustomerGroup.Name) CustomerGroupNames
            from
                customer 
	            inner join supplierarrival on supplierarrival.CustomerId = customer.CustomerId 
                inner join supplierarrivalretail on supplierarrivalretail.SupplierArrivalId = supplierarrival.SupplierArrivalId
                left join (select
					            SupplierArrivalRetailId,
                                max(supplierarrivalcommunication.CreatedDate) maxCreatedDate,
					            SUBSTRING_INDEX(group_concat(Message order by supplierarrivalcommunication.CreatedDate desc separator '<$s$>'), '<$s$>', 1) LastMessage
				            from
					            supplierarrivalcommunication				
				            group by
					            SupplierArrivalRetailId) as Communication on Communication.SupplierArrivalRetailId = SupplierArrivalRetail.SupplierArrivalRetailId
                left join (customergroupcustomer inner join customergroup on customergroupcustomer.CustomerGroupId = customergroup.CustomerGroupId and customergroup.CustomerGroupTypeId = 1 ) on supplierarrival.CustomerId = customergroupcustomer.CustomerId                                                            
            where
                supplierarrival.WarehouseId = @WarehouseId and
                supplierarrivalretail.State = @State
                {0}
            group by
               SupplierArrival.SupplierArrivalId,
               SupplierArrivalRetail.SupplierArrivalRetailId,
               supplierarrival.CustomerId,
               LastMessage,
               SupplierName,
               ActionDate,
               AppointmentDate,
               PaletteCount,
               WarehouseId,
               PackCount,
               supplierarrivalretail.State";

        public const string SQL_CUSTOMERS_WAREHOUSE_GET =
            @"select 
                distinct 
                customer.CustomerId,
                customer.Code,
                customer.Name
            from 
                Customer left join 
		        (customergroupcustomer inner join customergroup on customergroupcustomer.CustomerGroupId = customergroup.CustomerGroupId) on customer.CustomerId = customergroupcustomer.CustomerId
            where 
                WarehouseId=?WarehouseId and IsActive=1 {0} order by Code";
        public const string SQL_SUPPLIER_ARRIVAL_COMMUNICATION_GET = @"
            Select SupplierArrivalCommunication.SupplierArrivalCommunicationId,
    SupplierArrivalRetail.SupplierArrivalRetailId,
    SupplierArrival.SupplierArrivalId,
    SupplierArrival.CustomerId,
    SupplierArrivalCommunication.Login,
    SupplierArrivalCommunication.Message,
    SupplierArrival.SupplierOrderReference, supplierarrivalcommunication.Type AS Type, supplierarrivalcommunication.CreatedDate AS CreatedDate  from SupplierArrivalRetail
            inner join SupplierArrival on SupplierArrivalRetail.SupplierArrivalId = supplierarrival.SupplierArrivalId 
            inner join SupplierArrivalCommunication  on SupplierArrivalCommunication.SupplierArrivalRetailId = supplierarrivalretail.SupplierArrivalRetailId
            where SupplierArrivalRetail.SupplierArrivalRetailId = @ArrivalId order by SupplierArrivalCommunication.CreatedDate
            ";
        public const string SQL_SUPPLIER_ARRIVAL_WEEK_GET = @"
            SELECT SupplierArrival.WarehouseId,SupplierOrderReference as OrderReference ,customer.Name AS CustomerName,
            Customer.Code AS CustomerCode,SupplierArrival.PackCount,SupplierArrival.SupplierName,
            SupplierArrival.Comment as RDVComment, SupplierArrivalId,supplierarrivalcontact.SupplierArrivalContactId,
            CreatedDate,SupplierArrival.CustomerId,AppointmentDate,PaletteCount,supplierarrivalcontact.Name as ContactName,
            supplierarrivalcontact.Email as ContactEmail,supplierarrivalcontact.PhoneNumber as ContactPhoneNumber,supplierarrivalcontact.Comment as ContactComment
            from SupplierArrival 
            INNER JOIN Customer ON customer.CustomerId = SupplierArrival.CustomerId   
            left outer JOIN supplierarrivalcontact  ON supplierarrivalcontact.SupplierArrivalContactId = SupplierArrival.SupplierArrivalContactId  
            where   WEEK(AppointmentDate) = @Week and YEAR(AppointmentDate) = @Year and SupplierArrival.WarehouseId = @WarehouseId;
            ";
        public const string SQL_SUPPLIER_ARRIVAL_GET = @"
            SELECT SupplierArrival.WarehouseId,SupplierOrderReference as OrderReference,customer.Name AS CustomerName,
            Customer.Code AS CustomerCode,SupplierArrival.PackCount,SupplierArrival.SupplierName,SupplierArrival.Comment as Comment, 
            SupplierArrivalId,supplierarrivalcontact.SupplierArrivalContactId as ContactId,CreatedDate,SupplierArrival.CustomerId,AppointmentDate,
            PaletteCount,supplierarrivalcontact.Name as ContactName,supplierarrivalcontact.Email as ContactEmail,supplierarrivalcontact.PhoneNumber as ContactPhoneNumber,
            supplierarrivalcontact.Comment as ContactComment
            from SupplierArrival 
            INNER JOIN Customer ON customer.CustomerId = SupplierArrival.CustomerId   
            left outer JOIN supplierarrivalcontact  ON supplierarrivalcontact.SupplierArrivalContactId = SupplierArrival.SupplierArrivalContactId  
            where MONTH(AppointmentDate) = @Month and YEAR(AppointmentDate) = @Year and SupplierArrival.WarehouseId = @WarehouseId;
            ";

        public const string SQL_FIRST_DAY_OF_WEEK_GET = @"
            SELECT DATE_ADD( Res.start_day,INTERVAL 1 DAY) AS StartDay from 
            (SELECT week_num, DATE(DATE(@FirstDayOfYear + INTERVAL IF(DAYOFWEEK(@FirstDayOfYear) = 1,0,8 
            - DAYOFWEEK(@FirstDayOfYear)) DAY) + INTERVAL (week_num-1)*7 DAY) AS 'start_day' 
            FROM (SELECT @Week AS week_num) weeks  HAVING YEAR(start_day) = @Year AND week_num=@Week) Res";

        public const string SQL_ARRIVALS_TO_HANDLE_GET =
           @"select
	            Retail.SupplierArrivalId,
                SupplierOrderReference,
                supplierarrival.PaletteCount,
                supplierarrival.PackCount,
	            supplierarrival.PaletteCount + supplierarrival.PackCount as NbTotal,
                Customer.Name CustomerName,
                SupplierName, 
	            AppointmentDate,
                MIN(Retail.ActionDate) AS ActionDate,
	            COUNT(distinct case when Retail.State in (0,2) and Retail.ActionDate >= DATE_ADD(NOW(),INTERVAL @Delay DAY)then Retail.SupplierArrivalRetailId else null end) NbAttente,
	            COUNT(distinct case when Retail.State = 1 then Retail.SupplierArrivalRetailId else null end) NbProbleme,
	            COUNT(distinct case when Retail.State in (0,2) and Retail.ActionDate < DATE_ADD(NOW(),INTERVAL @Delay DAY)then Retail.SupplierArrivalRetailId else null end) NbRetard,
                group_concat(distinct CustomerGroup.Name) CustomerGroupNames
            from	 
	            customer 
	            inner join supplierarrival on supplierarrival.CustomerId = customer.CustomerId 
                inner join supplierarrivalretail Retail on supplierarrival.SupplierArrivalId = Retail.SupplierArrivalId 
	            left join (customergroupcustomer inner join customergroup on customergroupcustomer.CustomerGroupId = customergroup.CustomerGroupId and customergroup.CustomerGroupTypeId = 1 ) on customer.CustomerId = customergroupcustomer.CustomerId                                                            
            where
	            Retail.State <> 3 and
                supplierarrival.WarehouseId = @WarehouseId 
                {0}
            group by
	            Retail.SupplierArrivalId, 
                Customer.Name,
                SupplierName, 
	            AppointmentDate,
                SupplierOrderReference
            order by 
	            ActionDate desc";
        public const string SQL_ARRIVAL_TO_HANDLE_ID_GET = @"
            SELECT Retail.SupplierArrivalId, SupplierOrderReference, Retail.SupplierArrivalRetailId, customer.Name as CustomerName,
            SupplierName, Retail.State, Retail.ActionDate, 
            (SELECT supplierarrivalcommunication.Message FROM supplierarrivalcommunication 
            WHERE SupplierArrivalRetailId = Retail.SupplierArrivalRetailId 
            ORDER BY supplierarrivalcommunication.SupplierArrivalCommunicationId DESC LIMIT 1) AS Commentaire 
            FROM supplierarrivalretail Retail 
            INNER JOIN supplierarrival  ON supplierarrival.SupplierArrivalId = Retail.SupplierArrivalId 
            INNER JOIN Customer  ON supplierarrival.CustomerId = Customer.CustomerId 
            WHERE Retail.SupplierArrivalId = @SupplierArrivalId
            ORDER BY State DESC,ActionDate DESC
            ";
        public const string SQL_CUSTOMER_GROUPS_GET =
            @"select 
                customergroup.CustomerGroupId,
                customergroup.Name CustomerGroupName,
                customergrouptype.CustomerGroupTypeId,
                customergrouptype.Name CustomerGroupTypeName,
                customergrouptype.AcceptNature
            from 
                customergroup inner join customergrouptype on customergrouptype.customergrouptypeId = customergroup.customergrouptypeId
            {0}";
        public const string SQL_SUPPLIER_ARRIVAL_FOR_DAY_GET = @"
           SELECT SupplierArrival.WarehouseId,customer.Name AS CustomerName,SupplierOrderReference,Customer.Code AS CustomerCode,
            SupplierArrival.PackCount,SupplierArrival.State,SupplierArrival.SupplierName,SupplierArrival.Comment as  RDVComment, 
            SupplierArrivalId,supplierarrivalcontact.SupplierArrivalContactId,CreatedDate,SupplierArrival.CustomerId,AppointmentDate,
            PaletteCount,supplierarrivalcontact.Name as ContactName,supplierarrivalcontact.Email,supplierarrivalcontact.PhoneNumber,
            supplierarrivalcontact.Comment,
            group_concat(distinct CustomerGroup.Name) CustomerGroupNames
            from SupplierArrival 
            INNER JOIN Customer ON customer.CustomerId = SupplierArrival.CustomerId  
            INNER JOIN supplierarrivalcontact  ON supplierarrivalcontact.SupplierArrivalContactId = SupplierArrival.SupplierArrivalContactId 
            left join (customergroupcustomer inner join customergroup on customergroupcustomer.CustomerGroupId = customergroup.CustomerGroupId and customergroup.CustomerGroupTypeId = 1 ) on supplierarrival.CustomerId = customergroupcustomer.CustomerId                                                            
            where AppointmentDate = @Day and SupplierArrival.WarehouseId = @WarehouseId  {0} 
            group by
            SupplierArrival.WarehouseId,customer.Name,SupplierOrderReference,Customer.Code,
            SupplierArrival.PackCount,SupplierArrival.State,SupplierArrival.SupplierName,SupplierArrival.Comment, 
            SupplierArrivalId,supplierarrivalcontact.SupplierArrivalContactId,CreatedDate,SupplierArrival.CustomerId,AppointmentDate,
            PaletteCount,supplierarrivalcontact.Name,supplierarrivalcontact.Email,supplierarrivalcontact.PhoneNumber,
            supplierarrivalcontact.Comment
            Order by AppointmentDate DESC
            ";
    }
}
