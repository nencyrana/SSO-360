namespace Crosslog.Crossdesk360.Application.Features.CacheManagement.GetCacheExpiry
{
    public class GetCacheExpiryResult
    {
        public string Key { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiredAt { get; set; }
    }
}
