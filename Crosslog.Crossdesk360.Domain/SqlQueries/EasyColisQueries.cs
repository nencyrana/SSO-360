using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public static class EasyColisQueries
    {
        public const string SQL_PACK_LATEST_GET = @"select carrier.Name as CarrierName, pack.OrderId,carrier.CollectName, PackNumber,TrackingNumber,pack.OrderNumber,WeightEstablished,pack.InsuranceValue as Amount,pack.ParcelBarCode,pack.CarrierCode,pack.Login,pack.CreatedDate from pack inner join `order` on pack.OrderId=`order`.OrderId INNER JOIN carrier  ON pack.CarrierId = carrier.CarrierId where `order`.CustomerId=?CustomerId and Pack.HouseAirWaybillId is null and not `order`.StateCode IN('18', '19', '24', '25') and (Pack.MasterPackId is null or Pack.MasterPackId = 0) {0} order by PackId desc";

        public static SqlBuilder GetExportTrackingSQL(int truckId)
        {
            var builder = SqlBuilder.From<Pack>()
                      .JoinRaw("inner join masterpack on masterpack.masterpackid=pack.masterpackid")
                      .WhereRaw("masterpack.truckid=?TruckId")
                      .SelectRaw("pack.trackingnumber as Value,ordernumber as Label");

            builder.AddParameter("TruckId", truckId);
            return builder;
        }

        public static SqlBuilder GetPackNumberOnMasterPackInTruckSQL(int truckId)
        {
            var builder = SqlBuilder.From<Pack>()
                      .JoinRaw("inner join masterpack on masterpack.masterpackid=pack.masterpackid")
                      .WhereRaw("masterpack.truckid=?TruckId")
                      .SelectRaw("customerid as Value ,PackNumber as Label");

            builder.AddParameter("TruckId", truckId);
            return builder;
        }

        public static SqlBuilder GetUpcomingCollectesSQL(Guid customerId,
            DateTime startDate,
            DateTime endDate)
        {
            var builder = SqlBuilder.FromRaw("Collect C1")
                          .JoinRaw("INNER JOIN CarrierService ON C1.CarrierServiceCode = CarrierService.Code")
                          .WhereRaw("CustomerId=@CustomerId AND StartDate>=@StartDate AND EndDate < @EndDate AND CancelAttempt=0")
                          .SelectRaw(@"C1.CollectId,CustomerId, CollectNumber, StartDate, EndDate, CarrierServiceCode, CarrierService.Label AS ServiceName, 
            (SELECT COUNT(1) FROM CollectParcel CP WHERE CP.CustomerId=@CustomerId AND CP.CollectNumber=C1.CollectNumber) as Quantity , 8 as Weight");

            builder.AddParameter("CustomerId", customerId);
            builder.AddParameter("StartDate", startDate);
            builder.AddParameter("EndDate", endDate);

            return builder;
        }

        public static SqlBuilder GetEstablishmentByCustomerIdSQL(Guid customerId)
        {
            var builder = SqlBuilder.FromRaw("Establishment")
                          .JoinRaw(@"inner JOIN Customer ON Establishment.EstablishmentId = Customer.EstablishmentId
                            inner join Country on Establishment.CountryId = Country.CountryId")
                          .Where<Models.CarrierPlateform.Customer>(x => x.CustomerId == customerId)
                          .SelectRaw("Establishment.*, Country.Code as CountryCode");

            return builder;
        }
    }
}
