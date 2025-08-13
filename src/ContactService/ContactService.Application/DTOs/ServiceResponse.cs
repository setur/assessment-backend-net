using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ContactService.Application.DTOs
{
    public class ServiceResponse<T>
    {
        public T? Data { get; private set; }
        [JsonIgnore]
        public int StatusCode { get; private set; }
        public bool IsSuccessful { get; private set; }
        public List<string>? Errors { get; private set; }

        public static ServiceResponse<T> Success(T data, int statusCode) => new ServiceResponse<T> { Data = data, StatusCode = statusCode, IsSuccessful = true };
        public static ServiceResponse<T> Success(int statusCode) => new ServiceResponse<T> { Data = default(T), StatusCode = statusCode, IsSuccessful = true };
        public static ServiceResponse<T> Fail(List<string> errors, int statusCode) => new ServiceResponse<T> { Errors = errors, StatusCode = statusCode, IsSuccessful = false };
        public static ServiceResponse<T> Fail(string error, int statusCode) => new ServiceResponse<T> { Errors = new List<string> { error }, StatusCode = statusCode, IsSuccessful = false };
    }
}
