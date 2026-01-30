using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.SortingLocation)]
    public class SortingLocation
    {
        [Key]
        public int SortingLocationId { get; set; }
        public int? CustomerId { get; set; }
        public string? BoxNumber { get; set; }
        public string? Login { get; set; }
        public string Code { get; set; }
        public string? OrderNumber { get; set; }
        public int? BurstId { get; set; }
        public string FurnitureCode { get; set; }
    }
}
