using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Sortinginitial)]
    public class SortingInitial
    {
        [Key]
        public int SortingInitialId { get; set; }

        public int CustomerId { get; set; }

        public int ProductCode { get; set; }

        public int? BurstId { get; set; }

        [StringLength(50)]
        public string Login { get; set; }

        public DateTime SortingInitialTime { get; set; }
    }

}
