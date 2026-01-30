using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using System.Diagnostics;

namespace Crosslog.Crossdesk360.Infrastructure.Utilities
{
    public static class PreparationHelper
    {
        public static string BuildAdditionalConditions(int? preparationZoneId, List<string>? exceptOrderNumbers)
        {
            var conditions = new List<string>();

            if (preparationZoneId.HasValue)
                conditions.Add("preparationzoneid = @PreparationZoneId");
            else
                conditions.Add("preparationzoneid IS NULL");

            if (exceptOrderNumbers != null && exceptOrderNumbers.Count > 0)
            {
                var inParams = exceptOrderNumbers.Select((x, i) => $"@Order{i}");
                conditions.Add($"OrderNumber NOT IN ({string.Join(", ", inParams)})");
            }

            return conditions.Count > 0 ? " AND " + string.Join(" AND ", conditions) : "";
        }
        public static IEnumerable<OrderDocument> ExtractA4Documents(List<OrderDocument> documents, List<string> excludedTypes)
        {
            return documents
                .Where(x => !excludedTypes
                    .Any(ex => ex.Equals(x.DocumentType, StringComparison.OrdinalIgnoreCase)));
        }
        public static void AssignSessionInfoIfNotSet(TracingGenericResult result)
        {
            int customerId = 255;
            string login = "kishan";
            if (result.CustomerId == 0 && customerId != 0)
            {
                result.CustomerId = customerId;
            }
            if (string.IsNullOrEmpty(result.Environment))
            {
                result.Environment = AppConsts.PreparationAutoConsts.MAINURL.Replace("http://", "").Replace("https://", "");
            }
            if (string.IsNullOrEmpty(result.Login) && !string.IsNullOrEmpty(login))
            {
                result.Login = login;
            }
            result.StackTrace = new StackTrace(2, true).ToString();
        }
    }
}
