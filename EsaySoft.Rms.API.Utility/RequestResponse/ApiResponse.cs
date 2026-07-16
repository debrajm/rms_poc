using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Utilities.RequestResponse
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Message { get; set; }
        public T? Data { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IEnumerable<string>? Errors { get; set; }
        public int StatusCode { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? TotalCount { get; set; }

        public static ApiResponse<T> SuccessResponse(T? data, string? message = null!)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = (int)HttpStatusCode.OK
            };
        }

        public static ApiResponse<T> SuccessResponse(T? data, int? totalCount, string? message = null!)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                TotalCount = totalCount,
                StatusCode = (int)HttpStatusCode.OK
            };
        }

        public static ApiResponse<T> ErrorResponse(string? message = null!, IEnumerable<string>? errors = null!, int statusCode = (int)HttpStatusCode.InternalServerError)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message ?? "An error occurred.",
                Data = default!,
                Errors = errors,
                StatusCode = statusCode
            };
        }
    }
}
