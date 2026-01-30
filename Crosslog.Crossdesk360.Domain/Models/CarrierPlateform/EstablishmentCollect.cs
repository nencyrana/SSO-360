using System.ComponentModel.DataAnnotations;

namespace Crosslog.Crossdesk360.Domain.Models.CarrierPlateform
{
    public class EstablishmentCollect
    {
        [Key]
        public Guid EstablishmentCollectId
        {
            get; set;
        }

        public Guid EstablishmentId
        {
            get; set;
        }

        public Guid CustomerId
        {
            get; set;
        }

        public string ContactName
        {
            get; set;
        }

        public string PhoneNumber
        {
            get; set;
        }

        public Guid? BrandId
        {
            get; set;
        }

        public string Specification
        {
            get; set;
        }

        public string Email
        {
            get; set;
        }

        public Guid? CollectAgencyId
        {
            get; set;
        }

        public string CollectTimeComment
        {
            get; set;
        }

        public Guid? EstablishmentCollectDayId
        {
            get; set;
        }
    }
}
