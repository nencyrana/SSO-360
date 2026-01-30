using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models.CarrierPlateform
{
    [Table(AppConsts.Tables.Country, Schema = AppConsts.Schema.Dbo)]
    public class Country
    {
        [Key]
        public Guid CountryId { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; } = null!;
        public string? CodeIso3Digit { get; set; }
        public string? Zone { get; set; }
        public string? ZipCodeRegex { get; set; }
        public string? DiallingCode { get; set; }
        public decimal? MinimumPositionX { get; set; }
        public decimal? MinimumPositionY { get; set; }
        public decimal? MaximumPositionX { get; set; }
        public decimal? MaximumPositionY { get; set; }
        public string? CodeIso3Char { get; set; }
    }
}
