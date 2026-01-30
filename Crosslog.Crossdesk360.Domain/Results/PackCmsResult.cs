using System.ComponentModel;
using System.Runtime.Serialization;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class PackCmsResult
    {
        public int PackId
        {
            get; set;
        }
        public List<PackRetailCmsResult> Retails
        {
            get;
            set;
        }
    }
    public class PackRetailCmsResult
        {
            public string ProductId
            {
                get;
                set;
            }
            public string ProductAttributeId
            {
                get;
                set;
            }
            public string ProductReference
            {
                get;
                set;
            }
            public string ProductEan13
            {
                get;
                set;
            }
            public string ProductPrice
            {
                get;
                set;
            }
            public string ProductName
            {
                get;
                set;
            }
            public int ProductQuantity
            {
                get;
                set;
            }
            [DataMember(IsRequired = false)]
            [DefaultValue(typeof(System.Decimal), "0")]
            public decimal ProductUnitWeight
            {
                get; set;
            }
        }
}
