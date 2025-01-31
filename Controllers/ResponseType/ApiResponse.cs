using Newtonsoft.Json;
using System.Net;

namespace Controllers.ResponseType
{
    public class ApiResponse
    {
        public bool Success { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime RequestTime { get; set; }
        public object? Result { get; set; }

        public ApiResponse() { }
        public override string ToString() => JsonConvert.SerializeObject(this);
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime RequestTime { get; set; }
        public T? Result { get; set; }
        public ApiResponse() { }
        public override string ToString() => JsonConvert.SerializeObject(this);
    }
}
