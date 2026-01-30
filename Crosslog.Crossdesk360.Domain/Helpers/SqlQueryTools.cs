namespace Crosslog.Crossdesk360.Domain.Helpers
{
    public class SqlQueryTools
    {
        public static string EscapeString(string value)
        {
            string escapedString = string.Empty;
            foreach (char ch in value)
            {
                switch (ch)
                {
                    case '\\':
                        escapedString += "\\\\";
                        break;
                    case '\'':
                        escapedString += "\\\'";
                        break;
                    case '"':
                        escapedString += "\\\"";
                        break;
                    default:
                        escapedString += ch;
                        break;
                }
            }
            return escapedString;
        }
    }
}
