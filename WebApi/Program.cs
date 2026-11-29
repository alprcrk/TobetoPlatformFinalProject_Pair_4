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
using Microsoft.OpenApi.Models;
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
        Description = "Please enter a valid token",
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
builder.Services.AddDependencyResolvers(new ICoreModule[]
{
    new CoreModule()
    // yeni eklenecek modülleri buraya ekleyebiliriz
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseCors();
app.ConfigureCustomExceptionMiddleware();
// Sıra önemli: önce kimlik doğrulama (kim?), sonra yetkilendirme (izinli mi?)
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
