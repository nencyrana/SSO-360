using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.RecordLock)]
    public class RecordLock
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RecordLockId { get; set; } // Primary Key

        [Required]
        [Column(TypeName = "int")]
        [DefaultValue(0)] 
        public int CustomerId { get; set; }

        [Required]
        [MaxLength(15)]
        [Column(TypeName = "varchar(15)")]
        [DefaultValue(" ")] 
        public string Type { get; set; }

        [MaxLength(45)]
        [Column(TypeName = "varchar(45)")]
        public string Identifiant { get; set; }

        [Required]
        [MaxLength(30)]
        [Column(TypeName = "varchar(30)")]
        [DefaultValue(" ")] 
        public string Login { get; set; }

        [Required]
        [Column(TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }

        [MaxLength(150)]
        [Column(TypeName = "varchar(150)")]
        public string Critical { get; set; }
        // Constructor
        public RecordLock()
        {
            Type = " ";
            Login = " ";
            CreatedDate = DateTime.MinValue;
        }
    }
   
}
