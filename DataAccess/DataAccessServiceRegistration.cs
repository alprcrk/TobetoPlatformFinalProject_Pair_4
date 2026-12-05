using Core.Utilities.Security.JWT;
using DataAccess.Abstracts;
using DataAccess.Concretes;
using DataAccess.Contexts;
using Entities.Concretes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess
{
    public static class DataAccessServiceRegistration
    {
        public static IServiceCollection AddDataAccessServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Veritabanı sağlayıcısı "Database:Provider" ayarından seçilir:
            //   SqlServer (varsayılan) — asıl ortam
            //   Sqlite    — tek dosyalık demo / canlı önizleme ortamı
            //   InMemory  — otomatik testler
            string provider = configuration["Database:Provider"] ?? "SqlServer";
            string? connectionString = configuration.GetConnectionString("Tobeto");
            services.AddDbContext<TobetoContext>(options =>
            {
                switch (provider.ToLowerInvariant())
                {
                    case "sqlite":
                        options.UseSqlite(connectionString ?? "Data Source=tobeto.db");
                        break;
                    case "inmemory":
                        options.UseInMemoryDatabase(configuration["Database:Name"] ?? "Tobeto");
                        break;
                    default:
                        options.UseSqlServer(connectionString);
                        break;
                }
            });

            services.AddScoped<IUserDal, EfUserDal>();
            services.AddScoped<ICourseDal, EfCourseDal>();
            services.AddScoped<ICategoryDal, EfCategoryDal>();
            services.AddScoped<IInstructorDal, EfInstructorDal>();
            services.AddScoped<ISurveyDal, EfSurveyDal>();
            services.AddScoped<IUserSurveyDal, EfUserSurveyDal>();
            services.AddScoped<ICalendarDal, EfCalendarDal>();
            services.AddScoped<IUserCourseDal, EfUserCourseDal>();
            services.AddScoped<IAnnouncementDal, EfAnnouncementDal>();
            services.AddScoped<IUserAnnouncementDal, EfUserAnnouncementDal>();
            services.AddScoped<IAppealDal, EfAppealDal>();
            services.AddScoped<IUserAppealDal, EfUserAppealDal>();
            services.AddScoped<IEducationDal, EfEducationDal>();
            services.AddScoped<IOperationClaimDal, EfOperationClaimDal>();
            services.AddScoped<IUserOperationClaimDal, EfUserOperationClaimDal>();
            services.AddScoped<ICertificateDal, EfCertificateDal>();
            services.AddScoped<ISocialMediaDal, EfSocialMediaDal>();
            services.AddScoped<IExperienceDal, EfExperinceDal>();
            services.AddScoped<IForeignLanguageDal, EfForeignLanguageDal>();
            services.AddScoped<IExamDal, EfExamDal>();
            services.AddScoped<IUserExamDal, EfUserExamDal>();
            services.AddScoped<IExamQuestionDal, EfExamQuestionDal>();
            services.AddScoped<IQuestionAnswerDal, EfQuestionAnswerDal>();
            services.AddScoped<ISkillDal, EfSkillDal>();
            services.AddScoped<IUserSkillDal, EfUserSkillDal>();
            services.AddScoped<IPersonalInfoDal, EfPersonalInfoDal>();
            services.AddScoped<ILikeDal, EfLikedDal>();
            services.AddScoped<IFavouriteDal, EfFavouriteDal>();
            services.AddScoped<IAssignmentDal, EfAssignmentDal>();
            services.AddScoped<IAsyncContentDal, EfAsyncContentDal>();
            services.AddScoped<IContentLikedByUserDal, EfContentLikedByUserDal>();
            services.AddScoped<ICourseAsyncContentDal, EfCourseAsyncContentDal>();
            services.AddScoped<ICourseFavouritedByUserDal, EfCourseFavouritedByUserDal>();
            services.AddScoped<ICourseLikedByUserDal, EfCourseLikedByUserDal>();
            services.AddScoped<ICourseLiveContentDal, EfCourseLiveContentDal>();
            services.AddScoped<IFileDal, EfFileDal>();
            services.AddScoped<IHomeworkDal, EfHomeworkDal>();
            services.AddScoped<IHomeworkFileDal, EfHomeworkFileDal>();
            services.AddScoped<IInstructorSessionDal, EfInsturctorSessionDal>();
            services.AddScoped<ILiveContentDal, EfLiveContentDal>();
            services.AddScoped<IPasswordResetDal, EfPasswordResetDal>();
            services.AddScoped<ISessionDal, EfSessionDal>();
            services.AddScoped<IUserCalendarDal, EfUserCalendarDal>();

            return services;
        }
    }
}
