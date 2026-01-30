using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public static class TriColisQueries
    {
        public const string SQL_PACK_BY_ANY_BAR_CODE_GET =
            @"select
                PackId, 
                CustomerId,  
                PackNumber, 
                ParcelBarCode
            from
                pack
            where
                PackNumber = @AnyBarCode or ParcelBarCode = @AnyBarCode";

        public const string SQL_PACK_NOT_BLOCKED_BY_EXPEDITION_RETENTION_GET =
            @"select 
	            pack.PackId
            from 
	            pack inner join carrier on carrier.carrierid=pack.carrierid 
	            inner join `order` on pack.CustomerId = `order`.CustomerId
						              and pack.OrderNumber= `order`.OrderNumber
	            inner join (select 
					            max(carrierservice.ApplyExpeditionRetention) ApplyExpeditionRetention,
					            carrierservice.CarrierCode, 
					            carrierservice.CustomerId,
					            coalesce(STR_TO_DATE(case when trim(customerparametersetting.Value) = '' ||max(carrierservice.ApplyExpeditionRetention) =0 then null else trim(customerparametersetting.Value) end,'%d/%m/%Y'), current_date()) <= current_date() NoRetention
				            from 
					            carrierservice 
					            inner join customerparametersetting on carrierservice.CustomerId = customerparametersetting.CustomerId
					            inner join customerparameter on customerparametersetting.CustomerParameterId = CustomerParameter.CustomerParameterId
				            where
					            customerparameter.Code = 'pack_date_lettre_verte' OR customerparameter.Code = 'pack_date_lettre_destineo_kdo'
				            group by 
					            CarrierCode, 
					            CustomerId)carrierservice on `order`.CustomerId = carrierservice.CustomerId 
												             and carrier.CarrierCode = carrierservice.CarrierCode
            where	
	            pack.CustomerId = @CustomerId
                and pack.PackNumber = @PackNumber
                and carrierservice.NoRetention = 1";

        public const string SQL_PACK_NOT_BLOCKED_BY_EXPEDITION_RETENTION_NEXT_WORKING_DAY_GET =
           @"select 
	            pack.PackId
            from 
	            pack inner join carrier on carrier.carrierid=pack.carrierid 
	            inner join `order` on pack.CustomerId = `order`.CustomerId
						              and pack.OrderNumber= `order`.OrderNumber
	            left join (select     
								customerparametersetting.CustomerId,
								TIMESTAMP(coalesce(STR_TO_DATE(case trim(customerparametersetting.Value) when '' then null else trim(customerparametersetting.Value) end ,'%H:%i:%s'), CURRENT_TIME())) CuttOfExpeditionDate
							from 
								customerparametersetting 
								inner join customerparameter on customerparametersetting.CustomerParameterId = CustomerParameter.CustomerParameterId
							where
								customerparameter.Code ='SHIPPING_CUTOFF_HOUR'
								and customerparametersetting.Value<> customerparameter.DefaultValueWarehouse)CustomersConfiguratedWithPacksToBeSentNextDay on `order`.CustomerId = CustomersConfiguratedWithPacksToBeSentNextDay.CustomerId 
																																							  and carrier.CarrierCode in ('13', '471', '492')
                                                                                                                                                              and pack.CreatedDate >= CustomersConfiguratedWithPacksToBeSentNextDay.CuttOfExpeditionDate
            where	
	            pack.CustomerId = @CustomerId
                and pack.PackNumber = @PackNumber
                and CustomersConfiguratedWithPacksToBeSentNextDay.CustomerId is null";

        public const string SQL_COLLECT_NAME_BY_TRACKING_GET =
            @"select 
                collectname as Value
            from 
                carrier inner join pack on pack.carrierid=carrier.carrierid 
            where 
                parcelbarcode=?ParcelBarCode 
                and (Type=0 or exists (select 
                                            1 
                                        from 
                                            carrierservice 
                                        where 
                                            carrierservice.CarrierCode = carrier.CarrierCode 
                                            and carrierservice.CustomerId = pack.CustomerId
                                            and carrierservice.CustomerCarrier = 1))";

        public const string SQL_MASTER_AIR_WAYBILL_STATE_GET = @"
            select MasterAirWayBill.MasterAirWayBillId, MasterAirWayBill.State from HouseAirWayBill
            inner join MasterAirWayBill ON MasterAirWayBill.MasterAirWayBillId = HouseAirWayBill.MasterAirWayBillId
            WHERE HouseAirWayBill.HouseAirWayBillId = @HouseAirWayBillId
            ";
    }
}
