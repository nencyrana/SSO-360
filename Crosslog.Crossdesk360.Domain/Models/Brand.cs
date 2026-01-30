using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Brand)]
    public class Brand
    {
        [Key]
        [Column("BrandId")]
        public int BrandId { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(9)]
        [Column("Code")]
        public string Code { get; set; }

        [Required]
        [StringLength(30)]
        [Column("Label")]
        public string Label { get; set; }

        [StringLength(36)]
        [Column("Guid")]
        public string Guid { get; set; }

        [StringLength(30)]
        [Column("Name")]
        public string Name { get; set; }

        [StringLength(90)]
        [Column("Address")]
        public string Address { get; set; }

        [StringLength(30)]
        [Column("Address2")]
        public string Address2 { get; set; }

        [StringLength(30)]
        [Column("Address3")]
        public string Address3 { get; set; }

        [StringLength(30)]
        [Column("City")]
        public string City { get; set; }

        [StringLength(10)]
        [Column("ZipCode")]
        public string ZipCode { get; set; }

        [StringLength(30)]
        [Column("Country")]
        public string Country { get; set; }

        [StringLength(30)]
        [Column("ContactName")]
        public string ContactName { get; set; }

        [StringLength(120)]
        [Column("Email")]
        public string Email { get; set; }

        [StringLength(14)]
        [Column("PhoneNumber")]
        public string PhoneNumber { get; set; }

        [Column("LanguageId")]
        public int? LanguageId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("WebSiteUrl")]
        public string WebSiteUrl { get; set; }

        [Required]
        [Column("InvoiceCounterId")]
        public int InvoiceCounterId { get; set; }

        [StringLength(10)]
        [Column("LogoFileName")]
        public string LogoFileName { get; set; }

        [StringLength(5)]
        [Column("LogoFileExtension")]
        public string LogoFileExtension { get; set; }

        [Column("DocumentDistributionText")]
        public string DocumentDistributionText { get; set; }

        [Column("DocumentLegalText")]
        public string DocumentLegalText { get; set; }

        [Column("DocumentFooterText")]
        public string DocumentFooterText { get; set; }

        [StringLength(30)]
        [Column("GiftCardFontName")]
        public string GiftCardFontName { get; set; }

        [Column("GiftCardFontSize")]
        public int? GiftCardFontSize { get; set; }

        [Column("GiftCardTextPositionLeft")]
        public int? GiftCardTextPositionLeft { get; set; }

        [Column("GiftCardTextPositionTop")]
        public int? GiftCardTextPositionTop { get; set; }

        [Column("GiftCardWidth")]
        public decimal? GiftCardWidth { get; set; }

        [Column("GiftCardHeight")]
        public decimal? GiftCardHeight { get; set; }

        [Required]
        [Column("GiftCardOrderNumber")]
        public int GiftCardOrderNumber { get; set; } = 0;

        [Required]
        [Column("Active")]
        public int Active { get; set; } = 1;

        [Column("Counter")]
        public int? Counter { get; set; }

        [StringLength(150)]
        [Column("ReturnMailSubjet")]
        public string ReturnMailSubjet { get; set; }

        [StringLength(150)]
        [Column("ReturnMailSignature")]
        public string ReturnMailSignature { get; set; }

        [Required]
        [Column("SmsNotification")]
        public short SmsNotification { get; set; } = 0;

        [Required]
        [Column("EmailNotification")]
        public short EmailNotification { get; set; } = 0;

        [StringLength(10)]
        [Column("SmsSenderName")]
        public string SmsSenderName { get; set; }

        [StringLength(20)]
        [Column("EORINumber")]
        public string EORINumber { get; set; }

        public ICollection<AuthenticationUserBrand> AuthenticationUserBrand { get; set; }
    }
}
