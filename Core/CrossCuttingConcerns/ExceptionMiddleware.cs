using Core.CrossCuttingConcerns.Exceptions.Handlers;
using Microsoft.AspNetCore.Http;

namespace Core.CrossCuttingConcerns
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                if (context.Response.HasStarted)
                    throw;
                await HandleExceptionAsync(context.Response, exception);
            }
        }

        private static Task HandleExceptionAsync(HttpResponse response, Exception exception)
        {
            response.ContentType = "application/json";
            // Middleware tek örnek (singleton) çalışır; eşzamanlı isteklerde cevapların
            // karışmaması için her hata için yeni bir handler oluşturulur.
            var handler = new HttpExceptionHandler { Response = response };
            return handler.HandleExceptionAsync(exception);
        }
    }
}
