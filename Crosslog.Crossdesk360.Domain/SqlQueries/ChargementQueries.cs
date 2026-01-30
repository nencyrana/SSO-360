namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public class ChargementQueries
    {
       public const string SQL_CARRIER_LIST_GET =
            "select collectname from carrier inner join carrierparameters on carrierparameters.CarrierId=Carrier.CarrierId where not carrierplateformid is null {0} group by collectname";

    }
}
