namespace Crosslog.Crossdesk360.Domain.Extensions
{
    public static class StringExtension
    {
        public static string GetCustomSubsring(this string str, int length)
        {
            if (string.IsNullOrEmpty(str)) return string.Empty;

            return str.Length > 0 ? str.Substring(0, length) : str;
        }
    }
}
