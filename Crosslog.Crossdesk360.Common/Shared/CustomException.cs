namespace Crosslog.Crossdesk360.Common.Shared
{
    public class CustomException : Exception
    {
        public int StatusCode { get; }
        public string? Code { get; }

        public CustomException()
            : base("Unexpected Error")
        {
            StatusCode = 500; // Default to Forbidden
        }

        public CustomException(string message, int statusCode = 500)
            : base(message)
        {
            StatusCode = statusCode;
        }

        public CustomException(string message, int statusCode, Exception inner)
            : base(message, inner)
        {
            StatusCode = statusCode;
        }

        public CustomException(Error error)
            : base(message: error.Description)
        {
            StatusCode = (int)error.Status;
            Code = error.Code;
        }
    }
}
