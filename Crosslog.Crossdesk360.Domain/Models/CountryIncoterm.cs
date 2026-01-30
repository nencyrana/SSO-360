using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain
{
    [Table(AppConsts.Tables.CountryIncoterm)]
    public class CountryIncoterm
    {
        [Key]
        public int CountryIncotermId { get; set; }
        public int CountryId { get; set; }
        public int CustomerId { get; set; }
        public string Incoterm { get; set; } = string.Empty;
        public int? CarrierId { get; set; }
    }
}
