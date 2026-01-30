using Crosslog.Crossdesk360.Domain.Results;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace Crosslog.Crossdesk360.Infrastructure.Utilities
{
    public static class ToolsHelper
    {
        public static Task<string> GetHashValue(string input)
        {
            using MD5 md5 = MD5.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = md5.ComputeHash(bytes);
            string hash = Convert.ToHexString(hashBytes).ToLowerInvariant();
            return Task.FromResult(hash);
        }

        public static string TextToHexForZpl(string text)
        {
            byte[] ba = Encoding.UTF8.GetBytes(text);
            string hexString = BitConverter.ToString(ba);
            if (!string.IsNullOrEmpty(hexString))
            {
                hexString = $"_{hexString.Replace("-", "_", StringComparison.InvariantCultureIgnoreCase)}";
            }
            return hexString;
        }

        public static string GetTemporaryPath(IConfiguration configuration)
        {
            if(configuration == null) return string.Empty;

            string? path = configuration["TemporaryPath"];
            if (path != null && !path.Last().Equals('\\'))
            {
                path += "\\";
            }
            return path!;
        }
        public static string GetNextLocationPickingEntity(PickingResult pickingResult, List<PickingResult> pageLoadResult)
        {
            string nextLocation = string.Empty;
            if (pickingResult.CurrentQuantity > 0)
            {
                nextLocation = pickingResult.Location;
            }

            bool isNextPicking = false;
            foreach (PickingResult pickingEntitySearch in pageLoadResult)
            {
                if (isNextPicking)
                {
                    nextLocation = pickingEntitySearch.Location;
                }
                isNextPicking = pickingEntitySearch.Equals(pickingResult);
            }
            return nextLocation;
        }
    }
}
