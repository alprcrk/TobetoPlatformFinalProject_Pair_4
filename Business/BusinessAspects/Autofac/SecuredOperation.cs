using Business.Constants;
using Castle.DynamicProxy;
using Core.CrossCuttingConcerns.Exceptions.Types;
using Core.Extensions;
using Core.Utilities.Interceptors;
using Core.Utilities.IoC;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Business.BusinessAspects.Autofac
{
    public class SecuredOperation : MethodInterception
    {
        private string[] _roles;
        private IHttpContextAccessor _httpContextAccessor;

        //rolleri alıyoruz
        public SecuredOperation(string roles)
        {
            _roles = roles.Split(',');
            _httpContextAccessor = ServiceTool.ServiceProvider.GetService<IHttpContextAccessor>();

        }

        protected override void OnBefore(IInvocation invocation)
        {
            //kullanıcının yetkisi(claim) olup olmadığını kontrol ediyor
            var user = _httpContextAccessor.HttpContext?.User;
            var roleClaims = user?.ClaimRoles() ?? new List<string>();
            foreach (var role in _roles)
            {
                if (roleClaims.Contains(role.Trim()))
                {
                    return;
                }
            }
            // Genel Exception yerine AuthorizationException: istemciye 500 değil 403 döner
            throw new AuthorizationException(BusinessMessages.AuthorizationDenied);
        }
    }
}
