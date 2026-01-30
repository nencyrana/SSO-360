using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.LocationType)]
    public class LocationType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LocationTypeId { get; set; }

        [Required]
        [StringLength(1)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string Label { get; set; } = string.Empty;
    }
}
