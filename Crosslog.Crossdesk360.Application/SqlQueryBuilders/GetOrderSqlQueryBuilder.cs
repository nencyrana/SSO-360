using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Domain.Helpers;
using System.Text;

namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public class GetOrderSqlQueryBuilder
    {
        private readonly GetOrdersQuery query;
        private readonly int customerId;

        private const string Sql = @"select 
						distinct `order`.OrderNumber, 
						ExternalNumber,
						SaleCode,
						`order`.BrandCode {0}, 
						`order`.DeliveryDate, 
						AppointmentDate, 
						DocumentPrinted,
						deliveryaddress.CorporateName, 
						OrderDate, 
						OrderTime,
						`order`.OrderId,
						TotalOrder, 
						CodAmount, 
						Currency, 
						`order`.CarrierCode, 
						LastName, 
						Gauge,
						CONCAT(deliveryaddress.ZipCode,' (',deliveryaddress.Country,')') AS ZipCode,
						StateCode,
						`order`.LockCode,
						`order`.Comment,
						MsgGift,    
						MsgBusiness,
						OrderNumberMother, 
						Channel.ParameterValue, 
						`order`.RunLogisticDate,
						{1} PartialExpedition,
                        os.Label AS OrderState,
                         c.name AS CarrierName
					FROM 
						{2} `order` 
						LEFT JOIN OrderParameter Channel on `order`.OrderNumber = Channel.OrderNumber 
															and `order`.CustomerId = Channel.CustomerId  and ParameterName = 'Channel'
                        LEFT JOIN orderstate os ON os.Code = `order`.StateCode
                        LEFT JOIN carrier c ON c.CarrierCode = `order`.CarrierCode
						INNER JOIN deliveryaddress ON deliveryaddress.OrderNumber = `order`.OrderNumber 
															AND `order`.CustomerId = deliveryaddress.CustomerId 
						{3}
					WHERE `order`.CustomerId = @CustomerId {4} AND (OriginCode IS NULL OR OriginCode <> 'R') LIMIT @Limit";


        private readonly StringBuilder whereClause = new StringBuilder();
        private readonly StringBuilder innerJoins = new StringBuilder();
        private readonly StringBuilder customSelect = new StringBuilder();
        private string orderFrom = "`order`";
        private string brandColumn = ", '' as BrandName, 0 as BrandId ";

        public GetOrderSqlQueryBuilder(GetOrdersQuery query, int customerId)
        {
            this.query = query;
            this.customerId = customerId;
        }

        public string BuildQuery()
        {
            BuildPartialOrderSection();
            BuildMainQueryConditions();
            BuildBrandConditions();

            return string.Format(null, CompositeFormat.Parse(Sql),
                brandColumn,
                customSelect.ToString(),
                orderFrom,
                innerJoins.ToString(),
                whereClause.ToString());
        }

        private void BuildPartialOrderSection()
        {
            if (query.PartialOrder)
            {
                customSelect.Append(" coalesce(PartialOrders.PartialExpedition, 0) ");
                innerJoins.Append(@"
                LEFT JOIN (
                    SELECT 
                        OrderNumber, 
                        CustomerId, 
                        CASE COUNT(OrderLineId) WHEN 0 THEN 0 ELSE 1 END PartialExpedition
                    FROM 
                        orderline 
                    WHERE 
                        CustomerId = @CustomerId
                        AND InitialQuantity > Quantity
                    GROUP BY 
                        OrderNumber, 
                        CustomerId
                ) PartialOrders ON `order`.OrderNumber = PartialOrders.OrderNumber
                                  AND `order`.CustomerId = PartialOrders.CustomerId");
            }
            else
            {
                customSelect.Append(" 0 ");
            }
        }

        private void BuildMainQueryConditions()
        {
            if (query.Origine == 0)
            {
                BuildStandardQueryConditions();
            }
            else
            {
                BuildSpecialOriginConditions();
            }
        }

        private void BuildStandardQueryConditions()
        {
            AddConditionIfNotEmpty("`order`.CarrierCode", query.CarrierCode);

            if (!string.IsNullOrEmpty(query.HouseAirWaybillCode))
            {
                innerJoins.Append(" INNER JOIN Pack ON Pack.CustomerId=`order`.CustomerId AND pack.OrderNumber= `order`.OrderNumber ");
                innerJoins.Append(" LEFT JOIN houseairwaybill ON pack.HouseAirWaybillId = houseairwaybill.HouseAirWaybillId ");
                whereClause.Append($" AND (houseairwaybill.Code ='{SqlQueryTools.EscapeString(query.HouseAirWaybillCode)}' OR houseairwaybill.BookingNumber ='{SqlQueryTools.EscapeString(query.HouseAirWaybillCode)}') ");
            }

            if (query.QuickSearch && !string.IsNullOrEmpty(query.OrderNumber))
            {
                BuildQuickSearchCondition();
            }
            else
            {
                AddLikeConditionIfNotEmpty("`order`.OrderNumber", query.OrderNumber);
                AddLikeConditionIfNotEmpty("`order`.CustomerNumber", query.CustomerNumber);
                AddLikeConditionIfNotEmpty("`order`.ExternalNumber", query.ExternalNumber);
            }

            AddLikeConditionIfNotEmpty("LastName", query.CustomerName);
            AddLikeConditionIfNotEmpty("ZipCode", query.ZipCode);
            AddLikeConditionIfNotEmpty("CustomerBillNumber", query.Facture);
            AddLikeConditionIfNotEmpty("DeliveryAddress.CorporateName", query.Company);
            AddLikeConditionIfNotEmpty("DeliveryAddress.Country", query.CountryCode);

            AddDateRangeCondition("OrderDate", query.DateCreaDebut, query.DateCreaFin);

            if (!string.IsNullOrEmpty(query.Login))
            {
                whereClause.Append($" AND Event.OperatorLogin LIKE '%{SqlQueryTools.EscapeString(query.Login)}%' AND Event.Code='10'");
            }

            if (!string.IsNullOrEmpty(query.PackNumber))
            {
                if (string.IsNullOrEmpty(query.HouseAirWaybillCode))
                {
                    innerJoins.Append(" INNER JOIN Pack ON Pack.CustomerId=`order`.CustomerId AND pack.OrderNumber= `order`.OrderNumber ");
                }
                whereClause.Append($" AND (TrackingNumber LIKE '%{SqlQueryTools.EscapeString(query.PackNumber)}%')");
            }

            if (!string.IsNullOrEmpty(query.ProductCode))
            {
                innerJoins.Append(" INNER JOIN OrderLine ON `order`.OrderNumber = OrderLine.OrderNumber AND `order`.CustomerId = OrderLine.CustomerId ");
                whereClause.Append($" AND (orderline.ProductCode = '{SqlQueryTools.EscapeString(query.ProductCode)}')");
            }

            if (!string.IsNullOrEmpty(query.Blocked))
            {
                whereClause.Append($" AND LockCode = '{SqlQueryTools.EscapeString(query.Blocked)}'");
            }

            AddLikeConditionIfNotEmpty("`Order`.OrderNumberMother", query.OrderNumberMother);
            AddLikeConditionIfNotEmpty("ordergrouping.AuthorizationNumberPallet", query.AuthorizationNumberPallet);
            AddLikeConditionIfNotEmpty("`Order`.AuthorizationNumber", query.AuthorizationNumber);
            AddLikeConditionIfNotEmpty("`order`.SaleCode", query.SaleCode);

            BuildEventRelatedConditions();

            if (query.AuthenticationUserId != 0)
            {
                whereClause.Append($" AND `order`.AuthenticationUserId={query.AuthenticationUserId} ");
            }
        }

        private void BuildQuickSearchCondition()
        {
            var ordernumberLikeValue = $"'{SqlQueryTools.EscapeString(query.OrderNumber)}%'";
            orderFrom = $@"
            (
                SELECT * FROM `order` WHERE `order`.CustomerId = {customerId} AND `order`.OrderNumber LIKE {ordernumberLikeValue}
                UNION 
                SELECT * FROM `order` WHERE `order`.CustomerId = {customerId} AND `order`.CustomerNumber LIKE {ordernumberLikeValue}
                UNION 
                SELECT * FROM `order` WHERE `order`.CustomerId = {customerId} AND `order`.ExternalNumber LIKE {ordernumberLikeValue}
            )";
        }

        private void BuildEventRelatedConditions()
        {
            if (query.DateEtatDebut != null || query.DateEtatFin != null || !string.IsNullOrEmpty(query.Login))
            {
                innerJoins.Append(" INNER JOIN event ON `order`.OrderNumber = event.OrderNumber AND `order`.CustomerId = event.CustomerId ");

                AddDateRangeCondition("event.StateDate", query.DateEtatDebut, query.DateEtatFin);

                if (!string.IsNullOrEmpty(query.OrderState))
                {
                    whereClause.Append($" AND Event.OrderState = '{SqlQueryTools.EscapeString(query.OrderState)}'");
                }
            }
            else if (!string.IsNullOrEmpty(query.OrderState))
            {
                if (query.OrderState == "-99")
                {
                    whereClause.Append(" AND LockCode = '1'");
                }
                else
                {
                    whereClause.Append($" AND StateCode = '{SqlQueryTools.EscapeString(query.OrderState)}'");
                }
            }
        }

        private void BuildSpecialOriginConditions()
        {
            switch (query.Origine)
            {
                case 1:
                    whereClause.Append("AND `order`.StateCode='101'");
                    if (query.AuthenticationUserId != 0)
                    {
                        whereClause.Append($" AND `order`.AuthenticationUserId={query.AuthenticationUserId} ");
                    }
                    break;
                case 2:
                case 3:
                    whereClause.Append("AND (`order`.StateCode='101' OR `order`.StateCode='102' OR `order`.StateCode='116' OR `order`.StateCode='10') ");
                    break;
                case 10:
                    whereClause.Append("AND (`order`.StateCode='10' OR `order`.StateCode='116') ");
                    break;
                case 11:
                    whereClause.Append("AND (`order`.StateCode>='12' AND `order`.StateCode<'70') AND OrderDate> DATE_ADD(now(), INTERVAL -30 DAY)");
                    break;
                case 12:
                    whereClause.Append("AND (`order`.StateCode='99') AND OrderDate > DATE_ADD(now(), INTERVAL -30 DAY) ");
                    break;
                case 13:
                    whereClause.Append("AND (`order`.StateCode='70' OR `order`.StateCode='75' OR `order`.StateCode='79') AND OrderDate > DATE_ADD(now(), INTERVAL -30 DAY) ");
                    break;
                case 14:
                    whereClause.Append("AND `order`.StateCode='102' AND OrderDate > DATE_ADD(now(), INTERVAL -30 DAY) ");
                    break;
            }
        }

        private void BuildBrandConditions()
        {
            if (query.ShowBrand == 1)
            {
                brandColumn = ",Brand.Label as BrandName, Brand.BrandId ";
                innerJoins.Append(" INNER JOIN Brand ON `order`.CustomerId = brand.CustomerId AND `order`.BrandCode = brand.Code ");
            }

            if (!string.IsNullOrEmpty(query.BrandCode))
            {
                whereClause.Append($" AND `Order`.BrandCode = '{SqlQueryTools.EscapeString(query.BrandCode)}'");
            }
        }

        // Helper methods
        private void AddConditionIfNotEmpty(string column, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                whereClause.Append($" AND {column} = '{SqlQueryTools.EscapeString(value)}'");
            }
        }

        private void AddLikeConditionIfNotEmpty(string column, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                whereClause.Append($" AND {column} LIKE '{SqlQueryTools.EscapeString(value)}%'");
            }
        }

        private void AddDateRangeCondition(string column, DateTime? startDate, DateTime? endDate)
        {
            if (startDate != null)
            {
                whereClause.Append($" AND {column} >= '{startDate.Value.ToString("yyyy-MM-dd")}'");
            }
            if (endDate != null)
            {
                whereClause.Append($" AND {column} <= '{endDate.Value.AddDays(1).ToString("yyyy-MM-dd")}'");
            }
        }


    }
}
