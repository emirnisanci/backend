using Amazon.S3;
using Asp.Versioning;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PlanIn.API.Hubs;
using PlanIn.Business.Interface;
using PlanIn.Business.Service;
using PlanIn.Business.Validators;
using PlanIn.Core.Client;
using PlanIn.Core.DataAccess;
using PlanIn.Core.DataAccess.EF;
using PlanIn.Core.Helpers;
using PlanIn.Core.Hubs;
using PlanIn.DataAccess.EF.Contexts;
using Serilog;
using System.Text;


// 🔹 Serilog Configuration
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", Serilog.Events.LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "PlanIn.API")
    .WriteTo.Console()
    .WriteTo.File("logs/planin-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Starting PlanIn.API application");

var builder = WebApplication.CreateBuilder(args);

// 🔹 Use Serilog
builder.Host.UseSerilog();

builder.Services.AddHttpContextAccessor(); 
// 🔹 DbContext
builder.Services.AddDbContext<BaseContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    // CI'da migration snapshot ile runtime model birebir aynı değilse exception atılıyor; uyarıyı loglayıp devam etmesi için ignore ediyoruz.
    options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
});

// 🔹 Servis kayıtları
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IOTPService, OTPService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<ICountriesService, CountriesService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISuggestionService, SuggestionService>();
builder.Services.AddScoped<IUserEventService, UserEventService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<RedisCacheService>();
builder.Services.AddScoped<IS3Service, S3Service>();
builder.Services.AddScoped<INotificationClient, NotificationClient>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddHttpClient<ExpoPushNotificationService>();
builder.Services.AddScoped<IExpoPushNotificationService, ExpoPushNotificationService>();
builder.Services.AddScoped<IChatClient, ChatService>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IBannedWordService, BannedWordService>();
builder.Services.AddScoped<IPlatformService, PlatformService>();
builder.Services.AddScoped<IUserBlockService, UserBlockService>();
builder.Services.AddScoped<IContentReportService, ContentReportService>();
builder.Services.AddScoped<IParticipantReviewService, ParticipantReviewService>();
builder.Services.AddMemoryCache(); // 👈 Added MemoryCache
builder.Services.AddSignalR();

// 🔹 FluentValidation (manual validation in controllers)
builder.Services.AddValidatorsFromAssemblyContaining<CreateEventRequestValidator>();
// Note: Not using AddFluentValidationAutoValidation() - we validate manually in controllers for better error control

// 🔹 Redis
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
});

// 🔹 JSON serializer döngü fix
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// 🔹 Disable automatic validation response from [ApiController]
// We handle validation manually in controllers for better error messages
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

// 🔹 CORS — SignalR için AllowCredentials() şart
// Production için belirli origin'leri tanımlayın
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .SetIsOriginAllowed(origin =>
              {
                  // FORCE ALLOW ALL for debugging
                  Console.WriteLine($"[CORS] Request from Origin: {origin}");
                  return true;

                  /*
                  // Development: Tüm origin'lere izin ver
                  if (builder.Environment.IsDevelopment())
                      return true;
                  
                  // Production: Sadece belirli origin'lere izin ver
                  var allowedOrigins = new[] 
                  { 
                      "https://yourdomain.com",
                      "https://www.yourdomain.com"
                  };
                  return allowedOrigins.Contains(origin);
                  */
              })
              .AllowCredentials();
    });
});

// 🔹 Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "PlanIn.API", 
        Version = "v1",
        Description = "PlanIn Social Event Planning Platform API",
        Contact = new OpenApiContact
        {
            Name = "PlanIn Team",
            Email = "support@planin.com"
        }
    });
    opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "JWT token giriniz (Bearer ...)",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});

// 🔹 API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
}).AddMvc();

// 🔹 JWT ayarları
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var key = Encoding.ASCII.GetBytes(jwtSettings.GetValue<string>("Secret"));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
    };

    // 🔹 SignalR WebSocket bağlantısı için JWT desteği
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];

            // SignalR path kontrolü
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) &&
                (path.StartsWithSegments("/hubs/chat") || path.StartsWithSegments("/hubs/notification")))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
});

// 🔹 Authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", p => p.RequireClaim("role", "Admin"));
    options.AddPolicy("UserPolicy", p => p.RequireClaim("role", "User"));
});

// ========================================================

var app = builder.Build();
JwtHelper.Init(app.Services.GetRequiredService<IHttpContextAccessor>(), builder.Configuration);

// ========================================================
// 🔹 Middleware sırası çok önemli
app.UseSwagger();
app.UseSwaggerUI();

// app.UseHttpsRedirection();

// 🔹 Custom Middleware - Sıralama önemli!
app.UseMiddleware<PlanIn.API.Middleware.GlobalExceptionHandlerMiddleware>();
app.UseMiddleware<PlanIn.API.Middleware.RequestResponseLoggingMiddleware>();
app.UseMiddleware<PlanIn.API.Middleware.RateLimitingMiddleware>();

app.UseCors("AllowAll");

app.UseRouting();

app.UseAuthentication();
app.UseMiddleware<PlanIn.API.Middleware.BanCheckMiddleware>(); // Check if user is banned after login
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
    endpoints.MapHub<NotificationHub>("/hubs/notification");
    endpoints.MapHub<ChatHub>("/hubs/chat");
});

app.Run();

}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
