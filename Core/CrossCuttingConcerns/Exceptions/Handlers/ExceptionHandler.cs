using Core.CrossCuttingConcerns.Exceptions.Types;
using FluentValidation;

namespace Core.CrossCuttingConcerns.Exceptions.Handlers
{
    public abstract class ExceptionHandler
    {
        // Eskiden yalnızca BusinessException ele alınıyordu; diğer tüm hatalar
        // (doğrulama, yetki vb.) SwitchExpressionException ile 500'e dönüşüyordu.
        public Task HandleExceptionAsync(Exception exception) =>
            exception switch
            {
                BusinessException businessException => HandleException(businessException),
                ValidationException validationException => HandleException(validationException),
                AuthorizationException authorizationException => HandleException(authorizationException),
                _ => HandleUnexpectedException(exception)
            };

        protected abstract Task HandleException(BusinessException businessException);
        protected abstract Task HandleException(ValidationException validationException);
        protected abstract Task HandleException(AuthorizationException authorizationException);
        protected abstract Task HandleUnexpectedException(Exception exception);
    }
}
