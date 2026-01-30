namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public static class QuickAccessQueries
    {
        public const string SQL_ORDER_STATES_FOR_SEARCH_GET = @" 
            select OrderState.Code, orderstatelabel.Label,Display from OrderState
            inner JOIN orderstatelabel ON OrderState.OrderStateId = OrderStateLabel.OrderStateId
            WHERE orderstatelabel.LanguageId = {0} and Display>0
            Order by  `Rank`,GLobalcode  
            ";
        public const string SQL_CARRIERS_GET =
           @"select carriercode,name,type from carrier inner join carrierparameters on carrierparameters.carrierid=carrier.carrierid and customerid=?CustomerId {0} order by DisplayRank";
        
        public const string SQL_ORDER_STATES_GET = @"
                            SELECT 
                                os.Code,
                                osl.Label,
                                os.Display
                            FROM OrderState os
                            LEFT JOIN OrderStateLabel osl 
                                ON os.OrderStateId = osl.OrderStateId 
                                AND osl.LanguageId = (
                                    SELECT LanguageId FROM Language WHERE Code = '{0}' LIMIT 1
                                )
                            where osl.Label is not null
                            ORDER BY os.`Rank`;";

    public const string SQL_GET_WAREHOUSE_LIST = @"
            select w.WarehouseId,w.Name,w.CustomsCleranceRequestEmail from AuthenticationUserWarehouse 
                        inner join Warehouse w on w.WarehouseId=AuthenticationUserWarehouse.WarehouseId
                        inner join AuthenticationUser on AuthenticationUser.AuthenticationUserId=AuthenticationUserWarehouse.AuthenticationUserId
                        where Login= '{0}'";
    }
}
