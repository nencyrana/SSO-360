using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.SupplierArrivalContact)]
    public class SupplierArrivalContact
    {
        public int SupplierArrivalContactId { get; set; }
        public int CustomerId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Comment { get; set; }

    }

}
