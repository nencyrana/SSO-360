using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Country)]
    public class Country
    {
        [Key]
        [Column("CountryId")]
        public int CountryId { get; set; }

        [Required]
        [Column("ContinentId")]
        public int ContinentId { get; set; }

        [Required]
        [StringLength(2)]
        [Column("Code")]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(25)]
        [Column("Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column("EuropeanUnion")]
        public short EuropeanUnion { get; set; } = 0;

        [StringLength(3)]
        [Column("Currency")]
        public string Currency { get; set; } = "EUR";

        [StringLength(3)]
        [Column("IsoCodeThreeDigit")]
        public string? IsoCodeThreeDigit { get; set; }

        [StringLength(3)]
        [Column("IsoCodeThreeChar")]
        public string? IsoCodeThreeChar { get; set; }

        [Required]
        [Column("EPGGroup")]
        public char EPGGroup { get; set; } = '0';

        [StringLength(3)]
        [Column("DialingPrefix")]
        public string DialingPrefix { get; set; } = "000";

        [StringLength(500)]
        [Column("RegExpZipCode")]
        public string? RegExpZipCode { get; set; }

        [Required]
        [Column("ZipCodeVerification")]
        public int ZipCodeVerification { get; set; } = 1;

        [Column("ZipCodeCompareCharCount")]
        public int? ZipCodeCompareCharCount { get; set; }

        [Required]
        [Column("ProvinceVerification")]
        public short ProvinceVerification { get; set; }

        // Navigation property for related Continent
        //[ForeignKey("ContinentId")]
        //public virtual Continent Continent { get; set; }
    }
}
