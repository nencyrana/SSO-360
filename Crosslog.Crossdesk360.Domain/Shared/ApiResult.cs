using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Domain.Shared
{
    public class ApiResult<T>
    {

        public bool IsSuccess { get; set; }

        public bool IsFailure { get; set; }
        public string? Message { get; set; }

        public Error Error { get; set; }
        public T? Data { get; set; }
        public MetaData? MetaData { get; set; }
    }
}
