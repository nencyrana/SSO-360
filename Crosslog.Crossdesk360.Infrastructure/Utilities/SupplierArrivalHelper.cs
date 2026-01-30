using Crosslog.Crossdesk360.Application.Features.Order.RePrint;
using Crosslog.Crossdesk360.Domain.Models;
using System.Globalization;

namespace Crosslog.Crossdesk360.Infrastructure.Utilities
{
    public static class SupplierArrivalHelper
    {
        public static string ConstructWhereClauseForCustomers(IReadOnlyList<Customer> customers, string tablename = "`order`", bool addBool = true)
        {
            string where = string.Empty;
            if (customers != null && customers.Count != 0)
            {
                where = addBool ? " and " : "";
                where = $" {where} {tablename}.customerId in ({string.Join(",", customers.Select(x => x.CustomerId))})";
            }

            return where;
        }

        public static string CreateCustomerGroupsConditions(string customerCode, string customerGroupName, int? customerGroupTypeId, int? customerGroupId)
        {
            string conditions = string.Empty;
            if (!string.IsNullOrEmpty(customerCode))
            {
                conditions += $" Customer.Code = '{customerCode}'";
            }
            if (!string.IsNullOrEmpty(customerGroupName))
            {
                if (!string.IsNullOrEmpty(conditions))
                {
                    conditions += " and ";
                }
                conditions += $" CustomerGroup.Name like '%{customerGroupName}%' ";
            }
            if (customerGroupTypeId.HasValue)
            {
                if (!string.IsNullOrEmpty(conditions))
                {
                    conditions += " and ";
                }
                conditions += $" customergrouptype.customerGroupTypeId = {customerGroupTypeId}";
            }
            if (customerGroupId.HasValue)
            {
                if (!string.IsNullOrEmpty(conditions))
                {
                    conditions += " and ";
                }
                conditions += $" customergroup.customerGroupId = {customerGroupId}";
            }
            if (!string.IsNullOrEmpty(conditions))
            {
                conditions = $" where {conditions}";
            }

            return conditions;
        }

        public static string PrintEtiquette(int supplierArrivalId, IReadOnlyList<int> createdRetailIds,
            string supplierName,
            string customerCode)
        {
            RePrintResult rePrintResult = new RePrintResult();
            int counter = 1;
            int totItems = createdRetailIds.Count;
            string today = DateTime.Now.ToString("d", CultureInfo.InvariantCulture);

            foreach (int id in createdRetailIds)
            {
                string retailId = id.ToString(CultureInfo.InvariantCulture).PadLeft(6, '0');

                if (false) //(currentUser.HaveShell && currentUser.LocalPrint)
                {
                    string directive = string.Join("|", new[]
                    {
                        "$SUPPLIERARRIVAL",
                        retailId,
                        supplierName,
                        customerCode,
                        today,
                        counter.ToString(),
                        totItems.ToString(),
                        supplierArrivalId.ToString(),
                        "",  // empty field
                        ""
                    });
                    rePrintResult.PrinterDirectOrder.Add(directive);
                }

                counter++;
            }
            if (rePrintResult.PrinterDirectOrder.Count > 0)
            {
                return String.Concat(rePrintResult.PrinterDirectOrder);
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
