using DataAccess.Contexts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess
{
    public static class DatabaseInitializer
    {
        /// <summary>
        /// Uygulama açılışında veritabanı şemasını bir kez oluşturur.
        /// Önceden bu işlem DbContext'in yapıcısında her istekte çalışıyordu.
        /// "Database:EnsureCreated" false yapılırsa atlanır (ör. şema migration ile yönetiliyorsa).
        /// </summary>
        public static void InitializeDatabase(this IServiceProvider services, IConfiguration configuration)
        {
            if (!configuration.GetValue("Database:EnsureCreated", true))
                return;

            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TobetoContext>();
            context.Database.EnsureCreated();
        }
    }
}
