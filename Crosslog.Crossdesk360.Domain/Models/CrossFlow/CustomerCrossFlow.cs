using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models.CrossFlow
{
    [Table(AppConsts.Tables.Customer)]
    public class CustomerCrossFlow
    {
        [Key]
        public Guid CustomerId { get; set; }
        public short Type { get; set; }
        [MaxLength(25)]
        public required string Name { get; set; }
        [MaxLength(150)]
        public string? PrestashopWebServiceUrl { get; set; }
        [MaxLength(100)]
        public string? PrestashopWebServiceKey { get; set; }
        [MaxLength(20)]
        public required string CrosslogWebServiceLogin { get; set; }
        [MaxLength(20)]
        public required string CrosslogWebServicePassword { get; set; }
        [MaxLength(20)]
        public string? CarrierWebServiceLogin { get; set; }
        public DateTime? ProductUpdatedDate { get; set; }
        public DateTime? CustomerOrderUpdatedDate { get; set; }
        public Guid? CustomerOrderStateTransmitId { get; set; }
        public Guid? CustomerOrderStateErrorId { get; set; }
        public Guid? CustomerOrderStateCancelId { get; set; }
        public Guid? CustomerOrderStateExpediedId { get; set; }
        [MaxLength(150)]
        public string? CmsBackOfficeUrl { get; set; }
        [MaxLength(50)]
        public string? CmsBackOfficeLogin { get; set; }
        [MaxLength(50)]
        public string? CmsBackOfficePassword { get; set; }
        public short StockManagement { get; set; }
        public short PickupPointMap { get; set; }
        public short SendErrorWebService { get; set; }
        public int CustomerOrderMonitoringId { get; set; }
        public short LockFlow { get; set; }
        public DateTime? SupplierOrderUpdatedDate { get; set; }
        public DateTime? CustomerReturnUpdatedDate { get; set; }

    }
}
