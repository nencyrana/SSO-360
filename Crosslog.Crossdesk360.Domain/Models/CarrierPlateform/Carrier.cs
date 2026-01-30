using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models.CarrierPlateform
{
    [Table(AppConsts.Tables.Carrier, Schema = AppConsts.Schema.Dbo)]
    public class Carrier
    {
        [Key]
        public Guid CarrierId { get; set; }

        [MaxLength(50)]
        public string Name { get; set; }

        [MaxLength(50)]
        public string Code { get; set; }

        public decimal? MaximumPackWeight { get; set; }

        [MaxLength(150)]
        public string TrackingUrl { get; set; }

        [MaxLength(120)]
        public string Email { get; set; }

        public decimal? NationalLimit { get; set; }

        public decimal? NationalFirstKilo { get; set; }

        public decimal? NationalAdditionalKilo { get; set; }

        public decimal? InternationalLimit { get; set; }

        public decimal? InternationalFirstKilo { get; set; }

        public decimal? InternationalAdditionalKilo { get; set; }

        public int? Billable { get; set; }

        public int? CalculDelay { get; set; }

        public short? Planning { get; set; }

        public short? PlanningSaturday { get; set; }

        [MaxLength(50)]
        public string PlanningSunday { get; set; }
        public string CarrierCode { get; set; }
        public int Pod { get; set; }
    }

}
