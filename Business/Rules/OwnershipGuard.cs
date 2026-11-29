using Business.Constants;
using Core.CrossCuttingConcerns.Exceptions.Types;
using Core.Extensions;
using Core.Utilities.IoC;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Business.Rules
{
    /// <summary>
    /// Güncellenen/silinen kaydın, isteği yapan kullanıcıya ait olduğunu doğrular.
    /// İstek gövdesindeki UserId değiştirilerek başkasının kaydına erişilmesini engeller.
    /// Admin rolü muaftır; HTTP isteği dışındaki iç çağrılarda kontrol yapılmaz.
    /// </summary>
    public static class OwnershipGuard
    {
        public static void EnsureOwner(Guid ownerUserId)
        {
            var httpContextAccessor = ServiceTool.ServiceProvider?.GetService<IHttpContextAccessor>();
            var user = httpContextAccessor?.HttpContext?.User;
            if (user == null || user.IsAdmin())
                return;

            if (user.GetUserId() != ownerUserId)
                throw new AuthorizationException(BusinessMessages.AuthorizationDenied);
        }
    }
}
