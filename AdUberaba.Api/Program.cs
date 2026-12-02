using System.Text;
using AdUberaba.Api.Data;
using AdUberaba.Api.Dtos;
using AdUberaba.Api.Services;
using AdUberaba.Api.Services.Auth;
using AdUberaba.Api.Services.Members;
using AdUberaba.Api.Services.Ministers;
using AdUberaba.Api.Services.Documents;
using AdUberaba.Api.Services.Congregations;
using AdUberaba.Api.Services.Geocoding;
using AdUberaba.Api.Services.FieldAgenda;
using AdUberaba.Api.Services.PrayerRequests;
using AdUberaba.Api.Services.PrayerCircles;
using AdUberaba.Api.Services.Instagram;
using AdUberaba.Api.Services.YoutubeService;
using AdUberaba.Api.Services.Email;
using AdUberaba.Api.Middleware;
using AdUberaba.Api.Settings;
using Aduberaba.Data.Entities;
using Aduberaba.Data.Interfaces;
using Aduberaba.Data.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("A configuração Jwt é obrigatória.");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Aduberaba API",
        Version = "v1"
    });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Informe: Bearer {seu_token}"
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
            Array.Empty<string>()
        }
    });
});

builder.Services.AddDbContext<AdUberabaContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<YoutubeOptions>(builder.Configuration.GetSection("Youtube"));
builder.Services.Configure<ScheduleOptions>(builder.Configuration.GetSection("Schedule"));
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));
builder.Services.Configure<GoogleMapsOptions>(
    builder.Configuration.GetSection(GoogleMapsOptions.SectionName));
builder.Services.Configure<InstagramOptions>(
    builder.Configuration.GetSection(InstagramOptions.SectionName));
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<IYoutubeService, YoutubeService>();
builder.Services.AddHttpClient<IGoogleGeocodingService, GoogleGeocodingService>()
    .ConfigureHttpClient(client => client.Timeout = TimeSpan.FromSeconds(10));
builder.Services.AddHttpClient<IInstagramFeedService, InstagramFeedService>()
    .ConfigureHttpClient(client => client.Timeout = TimeSpan.FromSeconds(10));
builder.Logging.AddFilter(
    "System.Net.Http.HttpClient.IGoogleGeocodingService",
    LogLevel.Warning);
builder.Logging.AddFilter(
    "System.Net.Http.HttpClient.IInstagramFeedService",
    LogLevel.Warning);

builder.Services.AddScoped<IUsers, UserRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<ICongregationRepository, CongregationRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IMemberDocumentService, MemberDocumentService>();
builder.Services.AddScoped<IMinisterDocumentService, MinisterDocumentService>();
builder.Services.AddScoped<PrivateDocumentStorage>();
builder.Services.AddScoped<ICongregationService, CongregationService>();
builder.Services.AddScoped<IFieldAgendaService, FieldAgendaService>();
builder.Services.AddScoped<IPrayerRequestService, PrayerRequestService>();
builder.Services.AddScoped<IPrayerCircleService, PrayerCircleService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.Key))
        };
    });

builder.Services.AddAuthorization();
var corsOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();
if (builder.Environment.IsDevelopment())
{
    corsOrigins = corsOrigins.Append("http://localhost:4200").ToArray();
}

builder.Services.AddCors(options =>
    options.AddPolicy("Angular", policy => policy
        .WithOrigins(corsOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("Angular");
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<RequirePasswordChangeMiddleware>();
app.MapControllers();
app.Run();
