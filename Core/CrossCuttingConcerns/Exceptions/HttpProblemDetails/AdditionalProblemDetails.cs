using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Core.CrossCuttingConcerns.Exceptions.HttpProblemDetails
{
    // "type" değerleri frontend'deki src/core/errorHandlers/errorTypes.ts ile aynı olmalıdır.

    public class ValidationErrorProblemDetails : ProblemDetails
    {
        public ValidationErrorProblemDetails(IDictionary<string, string[]> errors)
        {
            Title = "Validation error(s)";
            Detail = "Girilen bilgiler geçersiz.";
            Status = StatusCodes.Status400BadRequest;
            Type = "https://www.example.com/validation-error";
            Errors = errors;
        }

        [JsonPropertyName("errors")]
        public IDictionary<string, string[]> Errors { get; }
    }

    public class AuthorizationProblemDetails : ProblemDetails
    {
        public AuthorizationProblemDetails(string detail)
        {
            Title = "Authorization error";
            Detail = detail;
            Status = StatusCodes.Status403Forbidden;
            Type = "https://example.com/probs/authorization";
        }
    }

    public class InternalServerErrorProblemDetails : ProblemDetails
    {
        public InternalServerErrorProblemDetails()
        {
            Title = "Internal server error";
            // Hata ayrıntısı (stack trace, SQL vb.) istemciye gönderilmez
            Detail = "Beklenmeyen bir hata oluştu.";
            Status = StatusCodes.Status500InternalServerError;
            Type = "https://example.com/probs/internal";
        }
    }
}
