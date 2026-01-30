using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    public class ProductInformationsInGS1
    {
        public bool IsValidGs1 = false;
        public string PcbCode { get; set; }
        public string ProductBarCode { get; set; }
        public DateTime? BestBeforeDate { get; set; }
        public string BatchNumber { get; set; }

        public static ProductInformationsInGS1 ParseGs1Barcode(string barcode)
        {
            var product = new ProductInformationsInGS1();

            if (barcode.StartsWith("]C1"))
            {
                barcode = barcode.Substring(3);
            }

            Regex regexWithBrackets = new Regex(@"\((.*?)\)(.*?)(?=\(|$)");
            Regex regexWithoutBrackets = new Regex(@"^(01|02)(\d{14})(15)?(\d{6})?(10)?(.*)");

            if (regexWithBrackets.IsMatch(barcode))
            {
                // Existing logic for barcodes with parentheses.
                foreach (Match match in regexWithBrackets.Matches(barcode))
                {
                    string ai = match.Groups[1].Value;
                    string value = match.Groups[2].Value;

                    switch (ai)
                    {
                        case "01":
                        case "02":
                            product.PcbCode = value;
                            product.ProductBarCode = value.TrimStart('0');
                            product.IsValidGs1 = true;
                            break;
                        case "15":
                            product.BestBeforeDate = new DateTime(int.Parse(DateTime.Now.Year.ToString().Substring(0, 2) + value.Substring(0, 2)),
                                       int.Parse(value.Substring(2, 2)),
                                       int.Parse(value.Substring(4, 2)));
                            break;
                        case "10":
                            product.BatchNumber = value;
                            break;
                    }
                }
            }
            else if (regexWithoutBrackets.IsMatch(barcode))
            {
                // New logic for barcodes without parentheses.
                Match match = regexWithoutBrackets.Match(barcode);
                if (match.Success)
                {
                    product.PcbCode = match.Groups[2].Value;
                    product.ProductBarCode = match.Groups[2].Value.TrimStart('0');
                    product.IsValidGs1 = true;

                    if (match.Groups[3].Success)
                    {
                        product.BestBeforeDate = new DateTime(int.Parse(DateTime.Now.Year.ToString().Substring(0, 2) + match.Groups[4].Value.Substring(0, 2)),
                                        int.Parse(match.Groups[4].Value.Substring(2, 2)),
                                        int.Parse(match.Groups[4].Value.Substring(4, 2)));
                    }

                    if (match.Groups[5].Success)
                    {
                        product.BatchNumber = match.Groups[6].Value;
                    }
                }
            }
            return product.IsValidGs1 ? product : null;
        }

        private static bool isCheckDigitValid(string value)
        {
            int sum = 0;

            for (int i = 0; i < value.Length - 1; i++)
            {
                sum += Convert.ToInt32(value[i].ToString());
            }

            return (Math.Ceiling(sum / 10.0) * 10 - sum).ToString().First() == value.Last();
        }
    }
}
