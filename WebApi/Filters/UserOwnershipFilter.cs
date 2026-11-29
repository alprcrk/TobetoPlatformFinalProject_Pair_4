using Core.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApi.Filters
{
    /// <summary>
    /// Kullanıcıların yalnızca kendi verileri üzerinde işlem yapmasını sağlar.
    /// İstekte "userId" sorgu parametresi ya da gövdedeki bir nesnenin "UserId" alanı varsa,
    /// bu değer token'daki kullanıcı Id'siyle aynı olmalıdır. Admin rolü bu kontrolden muaftır.
    /// </summary>
    public class UserOwnershipFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var user = context.HttpContext.User;
            if (user.Identity?.IsAuthenticated == true && !user.IsAdmin())
            {
                Guid? currentUserId = user.GetUserId();
                foreach (var argument in context.ActionArguments)
                {
                    Guid? requestedUserId = GetRequestedUserId(argument.Key, argument.Value);
                    if (requestedUserId.HasValue && requestedUserId.Value != currentUserId)
                    {
                        context.Result = new ForbidResult();
                        return;
                    }
                }
            }
            await next();
        }

        private static Guid? GetRequestedUserId(string name, object? value)
        {
            if (value is Guid guid)
                return string.Equals(name, "userId", StringComparison.OrdinalIgnoreCase) ? guid : null;

            if (value == null || value is string)
                return null;

            var property = value.GetType().GetProperty("UserId");
            if (property != null && (property.PropertyType == typeof(Guid) || property.PropertyType == typeof(Guid?)))
                return (Guid?)property.GetValue(value);

            return null;
        }
    }
}
