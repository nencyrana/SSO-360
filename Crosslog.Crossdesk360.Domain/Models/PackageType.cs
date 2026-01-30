using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.PackageType)]
    public class PackageType
    {
        public int PackageTypeId { get; set; }
        public int PackageTypeCategoryId { get; set; }
        public int PackageTypeCode { get; set; }
        public string Label { get; set; }
        public string? Comment { get; set; }
        public decimal Weight { get; set; }
        public decimal Volume { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public int PickAndPack { get; set; }
        public int Default { get; set; }
        public int Type { get; set; }
    }
}
