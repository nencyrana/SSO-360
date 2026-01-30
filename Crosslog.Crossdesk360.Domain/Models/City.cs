using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.City)]
    public class City
    {
        [Key]
        public int CityId { get; set; }
        public int CountryId { get; set; }
        public int? ProvinceId { get; set; }
        public string ZipCodeStart { get; set; }
        public string ZipCodeEnd { get; set; }
        public string ZipCodeNormalizeStart { get; set; }
        public string ZipCodeNormalizeEnd { get; set; }
        public string Name { get; set; }
        public int Doubloon { get; set; }
        public int Internal { get; set; }
    }
}
