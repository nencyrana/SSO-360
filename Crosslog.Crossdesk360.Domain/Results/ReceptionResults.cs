using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class ReceptionResults
    {
        public class CommandeFournisseurResult
        {
            #region Property
            public string? Number { get; set; }
            public string SupplierName { get; set; }
            public DateTime CreatedDate { get; set; }
            public string State { get; set; }
            public DateTime UpdatedDate { get; set; }
            #endregion

            #region Constructor
            public CommandeFournisseurResult()
            {
                Number = string.Empty;
                SupplierName = string.Empty;
                CreatedDate = DateTime.MinValue;
                State = string.Empty;
                UpdatedDate = DateTime.MinValue;
            }
            #endregion
        }
        
        public class ReceptionToleranceResult
        {
            public int CustomerId { get; set; }
            public string CustomerCode { get; set; }
            public ReceptionToleranceType ToleranceType { get; set; }
            public string ToleranceTextValue { get; set; }
            public double ToleranceValue { get; set; }
            public int ToleranceQuantity { get; set; }
        }

    }
}
