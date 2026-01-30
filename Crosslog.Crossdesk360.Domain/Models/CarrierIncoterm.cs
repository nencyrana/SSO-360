using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table("carrierincoterm")]
    public class CarrierIncoterm
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CarrierIncotermId")]
        public int CarrierIncotermId { get; set; }

        [Required]
        [ForeignKey("Carrier")]
        [Column("CarrierId")]
        public int CarrierId { get; set; }

        [Required]
        [MaxLength(10)]
        [Column("IncotermInternal")]
        public string IncotermInternal { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("Name")]
        public string Name { get; set; }

        [Required]
        [MaxLength(10)]
        [Column("IncotermCarrier")]
        public string IncotermCarrier { get; set; }

        // Navigation Property
        public virtual Carrier Carrier { get; set; }
    }
}
