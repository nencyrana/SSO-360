namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results
{
    public class RetourRechercheResult
    {
        #region Propriété
        public int CustomerId
        {
            get; set;
        }
        public string OrderNumber
        {
            get; set;
        }
        public string IsExpeditionOrderExists
        {
            get; set;
        }
        public string KeyField
        {
            get; set;
        }
        public string? ReturnNumber
        {
            get; set;
        }
        public string CustomerName
        {
            get; set;
        }
        public string CustomerFirstName
        {
            get; set;
        }
        public string PostalCode
        {
            get; set;
        }
        public DateTime Date
        {
            get; set;
        }
        #endregion
    }
}
