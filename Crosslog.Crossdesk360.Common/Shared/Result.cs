using System.Net;

namespace Crosslog.Crossdesk360.Common.Shared
{
    public class Result
    {
        internal Result(bool isSuccess, Error error, object? data = null, string? message = null)
        {
            if (isSuccess && error != Error.None ||
                !isSuccess && error == Error.None)
            {
                throw new ArgumentException("Invalid Eror", nameof(error));
            }

            IsSuccess = isSuccess;
            Error = error;
            Data = data;
            Message = message;
        }

        public bool IsSuccess { get; }

        public bool IsFailure => !IsSuccess;
        public string? Message { get; }
        public string? MetaMessage { get; set; }
        public Error Error { get; }
        public List<ValidationError>? ValidationErrors { get; init; }
        public object? Data { get; }
        public MetaData? MetaData { get; set; }
        public Dictionary<string, string>? CachingVersions { get; set; }

        public static Result Success(object? data = null, string? message = null) => new(true, Error.None, data, message);
        public static Result Failure(Error error, int status = (int)HttpStatusCode.BadRequest) => new(false, error);
        public static Result Failure(List<ValidationError>? validationErrors, Error error) => new(false, error) { ValidationErrors = validationErrors };
    }

    public sealed record Error(string Code, string Description, int? Status = (int)HttpStatusCode.BadRequest)
    {
        public static readonly Error None = new(string.Empty, string.Empty, null);
    }

    public sealed record MetaData(long Duration, DateTime Received);

    public sealed record ValidationError(string Field, string Message);


    public class Result<T> : Result
    {
        private Result(bool isSuccess, Error error, T? value = default, string? message = null)
            : base(isSuccess, error, value, message) { }

        public new T? Data => (T?)base.Data;

        public static Result<T> Success(T value, string? message = null) => new(true, Error.None, value, message);

        public static Result<T> Failure(Error error, List<ValidationError>? validationErrors = null)
            => new(false, error) { ValidationErrors = validationErrors };
    }
}
