using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Infrastructure.Utilities
{
    public static class CustomExceptionHelper
    {
        public static CustomException ThrowCustomException(Error customError)
        {
            return ThrowException(customError);
        }

        public static CustomException ThrowCustomException(Error customError, Dictionary<string, string>? keyValues)
        {
            return ThrowException(customError, keyValues);
        }

        public static CustomException ThrowException(Error error,
            Dictionary<string, string>? keyValues = null)
        {
            string message = error.Description;

            if (keyValues?.Count > 0)
            {
                foreach (var pair in keyValues)
                {
                    message = message.Replace(pair.Key, pair.Value, StringComparison.InvariantCulture);
                }
            }
            var formattedError = new Error(error.Code, message, error.Status);
            return new CustomException(formattedError);
        }
    }
}
