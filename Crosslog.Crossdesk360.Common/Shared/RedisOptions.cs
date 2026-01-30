namespace Crosslog.Crossdesk360.Common.Shared
{
    public class RedisOptions
    {
        public string Host { get; set; }
        public string Password { get; set; }
        public string User { get; set; }
        public int Port { get; set; }
    }
    public class CacheExpiryResult
    {
        public DateTime CreatedAt { get; set; }
        public DateTime ExpireAt { get; set; }
    }

}
