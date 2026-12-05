using Autofac;
using Autofac.Extensions.DependencyInjection;
using Business;
using Business.DependencyResolvers.Autofac;
using Core.CrossCuttingConcerns.Exceptions.Extension;
using Core.DependencyResolvers;
using Core.Extensions;
using Core.Utilities.IoC;
using Core.Utilities.Security.Encryption;
using Core.Utilities.Security.JWT;
using DataAccess;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;
using System.Threading.RateLimiting;
using WebApi.Filters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddBusinessServices();
builder.Services.AddDataAccessServices(builder.Configuration);
builder.Services.AddControllers(options =>
{
    // Tüm endpoint'ler varsayılan olarak giriş ister; herkese açık olanlar [AllowAnonymous] ile işaretlenir
    options.Filters.Add(new AuthorizeFilter());
    // Kullanıcılar yalnızca kendi verilerine (userId / UserId) erişebilir; admin hariç
    options.Filters.Add<UserOwnershipFilter>();
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Giriş yanıtındaki token değerini girin (\"Bearer \" yazmadan).",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new List<string>()
        }
    });
});

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(myBuilder => myBuilder.RegisterModule(new AutofacBusinessModule()));

// CORS: izin verilen adresler appsettings'teki "Cors:AllowedOrigins" listesinden okunur.
// PUT ve DELETE isteklerinin tarayıcıdan geçebilmesi için AllowAnyMethod gereklidir.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(option =>
{
    option.AddDefaultPolicy(configure =>
    {
        if (allowedOrigins.Length > 0)
            configure.WithOrigins(allowedOrigins);
        else
            configure.AllowAnyOrigin();
        configure.AllowAnyHeader();
        configure.AllowAnyMethod();
    });
});

var tokenOptions = builder.Configuration.GetSection("TokenOptions").Get<TokenOptions>();
if (string.IsNullOrWhiteSpace(tokenOptions?.SecurityKey))
    throw new InvalidOperationException(
        "TokenOptions:SecurityKey ayarlanmamış. Geliştirmede appsettings.Development.json, " +
        "üretimde TokenOptions__SecurityKey ortam değişkeni kullanılmalıdır.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidIssuer = tokenOptions.Issuer,
            ValidAudience = tokenOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = SecurityKeyHelper.CreateSecurityKey(tokenOptions.SecurityKey)
        };
    });
// Kaba kuvvet / spam koruması: giriş, kayıt ve şifre sıfırlama uçları IP başına dakikada 10 istekle sınırlı
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", httpContext => RateLimitPartition.GetFixedWindowLimiter(
        httpContext.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = builder.Configuration.GetValue("RateLimiting:AuthPermitPerMinute", 10),
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
});
// Render gibi bir proxy arkasında gerçek istemci IP'si ve https bilgisi X-Forwarded-* başlıklarından okunur
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});
builder.Services.AddHealthChecks();

builder.Services.AddDependencyResolvers(new ICoreModule[]
{
    new CoreModule()
    // yeni eklenecek modülleri buraya ekleyebiliriz
});

var app = builder.Build();

app.Services.InitializeDatabase(app.Configuration);

app.UseForwardedHeaders();
// Swagger geliştirmede her zaman, diğer ortamlarda "Swagger:Enabled" true ise açılır
if (app.Environment.IsDevelopment() || app.Configuration.GetValue("Swagger:Enabled", false))
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.DocumentTitle = "Tobeto API");
}
if (app.Configuration.GetValue("Https:Redirect", true))
    app.UseHttpsRedirection();
app.UseCors();
app.ConfigureCustomExceptionMiddleware();
app.UseRateLimiter();
// Sıra önemli: önce kimlik doğrulama (kim?), sonra yetkilendirme (izinli mi?)
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/health").AllowAnonymous();
app.MapControllers();

app.Run();

// Entegrasyon testlerinin (WebApplicationFactory) uygulamayı başlatabilmesi için
public partial class Program { }
