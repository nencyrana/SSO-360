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
    [Table(AppConsts.Tables.PrinterAddress)]
    public class PrinterAddress
    {
        [Key] 
        public int PrinterAddressId { get; set; }

        public string Name { get; set; }

        public string Url { get; set; }

        public string? PrivateUrl { get; set; }  

        public string Format { get; set; }
    }
}
