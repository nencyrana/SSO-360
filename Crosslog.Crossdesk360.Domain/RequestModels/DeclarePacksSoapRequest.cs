namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class BaseSoapRequest
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
    public class DeclarePacksSoapRequest : BaseSoapRequest
    {
        public string CarrierId { get; set; }
        public string CollectName { get; set; }
        public string ExpeditionNumber { get; set; }
        public string[] PacksNumbers { get; set; }
    }
}
