using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Order.CreateOrder
{
    public class TransportPlanEvaluatedResult
    {
        public int CustomerId { get; set; }
        public string CmsCarrierServiceCode { get; set; }
        public string CrosslogCarrierServiceCode { get; set; }

        public decimal? Weight { get; set; }
        public decimal PackWeightMax { get; set; }
        public decimal PackVolumeMax { get; set; }
        public decimal PackCount { get; set; }
        public decimal PackHeightMax { get; set; }
        public decimal PackLengthMax { get; set; }
        public decimal PackWidthMax { get; set; }
        public decimal PackDeveloppedMax { get; set; }
        public decimal Price { get; set; }
        public string Zipcode { get; set; }
        public bool HavePhone { get; set; }
        public string OrderNatureCode { get; set; }
        public string BrandCode { get; set; }
        public string[] PackageTypeLabel { get; set; }
        public string CurrentDayOfWeek { get; set; }
        public string LanguageCode { get; set; }
        public bool HaveMail { get; set; }
        public bool HaveCompany { get; set; }
        public string City { get; set; }
        public string CountryCode { get; set; }
        public string Incoterm { get; set; }
        public string OriginCountryCode { get; set; }
        public string OriginCity { get; set; }
        public string OriginZipCode { get; set; }
        public List<string?> ProductCodes { get; set; }
        public int OrderLinesCount { get; set; }
        public int ProductsCount { get; set; }
        public List<string?> ProductCategoryCodes { get; set; }
        public List<string?> ProductFamilyCodes { get; set; }
        public List<string?> ProductNatureCodes { get; set; }
        public List<string?> ProductSizes { get; set; }
        public string TimeOfPacking { get; set; }
        public bool IsManualOrder { get; set; }
        public bool IsNewOder { get; set; }
        public bool IsPacking { get; set; }



        public object GetFieldValue(string fieldName)
        {
            return GetType().GetProperty(fieldName)?.GetValue(this);
        }

        public static string[] GetPropertyNames()
        {
            return typeof(TransportPlanEvaluatedResult).GetProperties().Select(prop => prop.Name).ToArray();
        }
    }
}
