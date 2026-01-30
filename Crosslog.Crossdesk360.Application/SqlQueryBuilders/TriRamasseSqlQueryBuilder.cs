using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.SqlQueryBuilders
{
    public static class TriRamasseSqlQueryBuilder
    {
        public static SqlBuilder GET_ORDER_NATURE_OF_CUSTOMER(List<int> customerIds, int? customerGroupId)
        {
            var builder = SqlBuilder
                .FromRaw("ordernature")
                .JoinRaw(@"LEFT JOIN (
                        customergroupcustomer 
                        INNER JOIN customergroup 
                            ON customergroupcustomer.CustomerGroupId = customergroup.CustomerGroupId 
                            AND customergroup.CustomerGroupTypeId = 2
                    ) ON ordernature.CustomerId = customergroupcustomer.CustomerId")
                .SelectRaw(@"DISTINCT
                        ordernature.OrderNatureId, 
                        ordernature.CustomerId, 
                        ordernature.Code, 
                        ordernature.Label, 
                        ordernature.Active, 
                        ordernature.SerieCount, 
                        ordernature.Score, 
                        ordernature.MasterOrderNatureId")
                .WhereRaw("ordernature.CustomerId IN (@CustomerIds)");

            builder.AddParameter("CustomerIds", customerIds);

            if (customerGroupId.HasValue && customerGroupId > 0)
            {
                builder.WhereRaw("customergroup.CustomerGroupId = @CustomerGroupId");
                builder.WhereRaw("ordernature.OrderNatureId = COALESCE(customergroupcustomer.OrderNatureId, ordernature.OrderNatureId)");
                builder.AddParameter("CustomerGroupId", customerGroupId.Value);
            }
            return builder;
        }

        public static string FurnitureForCustomer(List<Customer> customers, List<OrderNature> orderNatures, int? customerGroupId)
        {
            var where = string.Empty;
            if (customerGroupId.HasValue)
            {
                where = ConstructWhereClauseForCustomersAndNatures(orderNatures, false);
                if (where == string.Empty)
                {
                    where = ConstructWhereClauseForCustomers(customers, "`order`", false);
                }
                }
                            else
                {
                    where = ConstructWhereClauseForCustomers(customers, "customer", false);
                }
                if (!string.IsNullOrEmpty(where))
                {
                    where = $" where {where}";
                }
                return string.Format(SQL_FURNITURES_FOR_CUSTOMERS_GET, where);
        }

        public const string SQL_FURNITURES_FOR_CUSTOMERS_GET =
                @"select 
                    customer.Code CustomerCode,    
	                sortinglocation.FurnitureCode,
                    sortinglocation.BurstId,
                    Count(distinct sortinglocation.BoxNumber) as BoxCount,
                    Login,
	                round(sum(burstretail.SortedQuantity) /sum(burstretail.quantity)*100,0) as Percent,
	                customergroupcustomer.CustomerGroupNames    
                from 
	                sortinglocation inner join customer on sortinglocation.CustomerId = customer.CustomerId
	                left join burstretail on burstretail.burstId = sortinglocation.BurstId                 
                    left join `order` on burstretail.OrderNumber = `order`.OrderNumber
						                    and burstretail.CustomerId = `order`.CustomerId
	                left join (select 	
					                customergroupcustomer.CustomerId, group_concat(distinct CustomerGroup.Name) CustomerGroupNames 
			                    from
					                customergroupcustomer inner join customergroup on customergroupcustomer.CustomerGroupId = customergroup.CustomerGroupId 
																                    and customergroup.CustomerGroupTypeId = 2 
			                    group by 
					                customergroupcustomer.CustomerId)customergroupcustomer on customer.CustomerId = customergroupcustomer.CustomerId                                                            
                    {0}
                group by 
	        sortinglocation.FurnitureCode
        ";


        public static string ConstructWhereClauseForCustomersAndNatures(
            List<OrderNature> orderNatures,
            bool addBool = true)
        {
            if (orderNatures == null || orderNatures.Count == 0)
                return string.Empty;

            string prefix = addBool ? "AND " : string.Empty;
            string inClause = string.Join(",",
                orderNatures.Select(x => $"({x.CustomerId},'{x.Code.Replace("'", "''")}')"));

            return $"{prefix}(`order`.CustomerId, `order`.OrderNature) IN ({inClause})";
        }

        private static string ConstructWhereClauseForCustomers(List<Customer> customers, string tableName = "`order`", bool addBool = true)
        {
            if (customers == null || customers.Count == 0)
                return string.Empty;

            string prefix = addBool ? "AND " : string.Empty;
            string ids = string.Join(",", customers.Select(c => c.CustomerId));
            return $"{prefix}{tableName}.CustomerId IN ({ids})";
        }
    }
}
