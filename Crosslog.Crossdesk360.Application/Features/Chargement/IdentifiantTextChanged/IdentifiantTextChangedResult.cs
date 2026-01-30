using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Application.Features.Chargement.IdentifiantTextChanged
{
    public class IdentifiantTextChangedResult 
    {
    }
    public class MasterPackResult
    {
        public int MasterPackId { get; set; }
        public string CollectName { get; set; }
        public string TrackingNumber { get; set; }
        public DateTime CreatedDate { get; set; }
        public decimal Height { get; set; }
        public decimal Width { get; set; }
        public decimal Length { get; set; }
        public string CustomerCode { get; set; }
        public string OrderNumber { get; set; }
        public string PackNumber { get; set; }
        public string ParcelBarCode { get; set; }
        [NotMapped]
        public List<FinishParcelingResult> PackEntities { get; set; }
        public string CustomerGroupName { get; set; }
        public DateTime? MaxSortingTime { get; set; }
        public DateTime? SortingTime { get; set; }
        public int? PackId { get; set; }
    }
}
