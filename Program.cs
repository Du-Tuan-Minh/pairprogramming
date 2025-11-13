
using AutoMapper;
using CloudinaryDotNet;
using FirebaseAdmin;
using FluentValidation.AspNetCore;
using Google;
using Google.Apis.Auth.OAuth2;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NpgsqlTypes;
using RealTimeCollaborativeApp.Data;
using RealTimeCollaborativeApp.Engines.Filter;
using RealTimeCollaborativeApp.ExternalServices;
using RealTimeCollaborativeApp.ExternalServices.Auth.Implementations;
using RealTimeCollaborativeApp.ExternalServices.Auth.Interfaces;
using RealTimeCollaborativeApp.ExternalServices.Media.Model;
using RealTimeCollaborativeApp.ExternalServices.NotificationSender.Implementations;
using RealTimeCollaborativeApp.ExternalServices.NotificationSender.Interfaces;
using RealTimeCollaborativeApp.Hubs;
using RealTimeCollaborativeApp.Mapping;
using RealTimeCollaborativeApp.Middleware;
using RealTimeCollaborativeApp.Services.Implementations;
using RealTimeCollaborativeApp.Services.Interfaces;
using RealTimeCollaborativeApp.Services.Realtime;
using RealTimeCollaborativeApp.Services.ServiceManager;
using RealTimeCollaborativeApp.Utils;
using Serilog;
using System.IO;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Load .env file if it exists, if not load appsettings
DotNetEnv.Env.Load();


// Add services to the container.
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiResponseFilter>(); // wrap all results
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()); // for enum as string in json
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();

// SignalR
builder.Services.AddMemoryCache();
builder.Services.AddSignalR();
builder.Services.AddSingleton<SessionRealtimeState>();

// EF Core DbContext
builder.Services.AddDbContext<PairProgrammingDbContext>(options =>
{
    options.UseNpgsql(Environment.GetEnvironmentVariable("COC_LEARN_MIGRATION"));
    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging()
            .LogTo(Console.WriteLine, LogLevel.Debug);
    }
});

// Logging DbContext
builder.Services.AddDbContext<LoggingDbContext>(options =>
    options.UseNpgsql(Environment.GetEnvironmentVariable("COC_LEARN_LOGGING_CONNECTION")));

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// JWT Authentication
// --- Firebase Admin init ---
var envPath = Environment.GetEnvironmentVariable("FIREBASE_CREDENTIAL_PATH");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.Authority = $"https://securetoken.google.com/{Environment.GetEnvironmentVariable("JWT_AUDIENCE")}";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER"),
            ValidAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE"),
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT_SECRET") ?? string.Empty)),
            ClockSkew = TimeSpan.Zero,

            // This is critical for role-based authorization
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = JwtRegisteredClaimNames.Email

        };

        //connect SignalR
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/session"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();
// Jwt for swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "CocLearn API", Version = "v1" });

    // Add JWT auth to Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: **Bearer &lt;your_token&gt;**"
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

// Validation (FluentValidation)
builder.Services.AddFluentValidationAutoValidation();

// Repositories
builder.Services.AddRepositories();
builder.Services.AddUnitOfWork();

// Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IServiceManager, ServiceManager>();
builder.Services.AddScoped<IExternalServiceManager, ExternalServiceManager>();
builder.Services.AddScoped<IPairSessionService, PairSessionService>();

// External services
builder.Services.AddScoped<IFirebaseAuthWrapper, FirebaseAuthWrapper>(); // use for firebase auth wrapper to unittest 

builder.Services.AddScoped<IJwtUtils, JwtUtils>();

// For run job in background

// For notification sender
// Access environment variables
var smtpHost = Environment.GetEnvironmentVariable("SMTP_HOST");
var smtpPort = int.Parse(Environment.GetEnvironmentVariable("SMTP_PORT") ?? "587");
var smtpUser = Environment.GetEnvironmentVariable("SMTP_USER");
var smtpPass = Environment.GetEnvironmentVariable("SMTP_PASS");
if (smtpHost == null || smtpUser == null || smtpPass == null)
{
    throw new Exception("Config of notification sender is not set all");
}
builder.Services.AddScoped<IEmailSender>(_ => new EmailSender(smtpHost, smtpPort, smtpUser, smtpPass));
builder.Services.AddSingleton<IFirebaseSender>(_ => new FirebaseSender());

// Register Cloudinary singleton
builder.Services.AddSingleton<Cloudinary>(sp =>
{
    var config = sp.GetRequiredService<IOptions<CloudinarySettings>>().Value;
    Account account = new Account(Environment.GetEnvironmentVariable("CLOUDINARY_NAME"),
                                    Environment.GetEnvironmentVariable("CLOUDINARY_API_KEY"),
                                    Environment.GetEnvironmentVariable("CLOUDINARY_API_SECRET"));
    return new Cloudinary(account);
});

builder.Services.AddRateLimiter(options =>
{
    // Global limiter per user/IP
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
    {
        string key;
        bool isAuthenticated = httpContext.User?.Identity?.IsAuthenticated == true;

        if (isAuthenticated)
        {
            key = $"user:{httpContext?.User?.Identity?.Name}";
            return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 120, // 120 req/min/user
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 2
            });
        }
        else
        {
            var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            key = $"ip:{ip}";
            return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 30, // 30 req/min/IP
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 1
            });
        }
    });

    // Specific policy for heavy endpoints (e.g. run code)
    options.AddTokenBucketLimiter("CodeExecution", opt =>
    {
        opt.TokenLimit = 5;
        opt.QueueLimit = 0;
        opt.ReplenishmentPeriod = TimeSpan.FromSeconds(60);
        opt.TokensPerPeriod = 5;
        opt.AutoReplenishment = true;
    });

    // On rejected
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsync(
            @"{""success"":false,""message"":""Rate limit exceeded. Please try again later.""}",
            token);
    };
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("http://localhost:5173",
                "https://localhost:7070")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

builder.Services.AddHttpClient("NotificationApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5000/"); 
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

var app = builder.Build();
// Enable CORS
app.UseRouting();
app.UseCors("AllowAll");

// Configure rate limiting
app.UseRateLimiter();
app.MapGet("/", () => "CocLearn API is running...");

// Middleware Pipeline
app.UseSwagger();
app.UseSwaggerUI();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

// Custom Middleware5173
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

// For filter schema
var logger = app.Services.GetRequiredService<ILogger<object>>();
FilterMetadataCache.SetLogger(logger);
DynamicQueryEngine.SetLogger(logger);
//await TestFilter.RunAllTests();


app.MapControllers();
app.MapHub<SessionHub>("/hubs/session");



app.Run();