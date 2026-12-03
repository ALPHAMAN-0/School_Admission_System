using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SchoolAdmission.Api.Data;
using SchoolAdmission.Api.Endpoints;
using SchoolAdmission.Api.Infrastructure;
using SchoolAdmission.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Hosting platforms that run the container (e.g. Vercel) pass the port to listen on in PORT.
// Without it Kestrel keeps ASPNETCORE_HTTP_PORTS (8080 in the Docker image).
if (int.TryParse(builder.Configuration["PORT"], out var platformPort) && platformPort > 0)
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{platformPort}");
}

// Request bodies are tiny JSON objects; refuse anything large before it is read.
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 16 * 1024);

// Errors: RFC 9457 problem details for everything, bad input is always a 4xx.
builder.Services.AddProblemDetails(options =>
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions.TryAdd("traceId", context.HttpContext.TraceIdentifier));
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new UtcDateTimeOffsetJsonConverter()));

// Configuration from environment variables (HOLD_DURATION_SECONDS etc.).
builder.Services.AddOptions<AdmissionOptions>()
    .Configure<IConfiguration>(AdmissionOptions.Bind)
    .ValidateOnStart();

// Database: ConnectionStrings__Default, or DATABASE_URL (see DatabaseConnection).
builder.Services.AddDbContext<AdmissionDbContext>((services, options) =>
{
    var connectionString = DatabaseConnection.Runtime(services.GetRequiredService<IConfiguration>());
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException(
            "Database connection string is missing. Set ConnectionStrings__Default or DATABASE_URL.");
    }

    options.UseNpgsql(connectionString);
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<AdmissionService>();
builder.Services.AddHostedService<HoldExpirySweeper>();

// CORS: the React app is served from a different origin. No cookies are used, so any listed
// origin (or any origin when CORS_ALLOWED_ORIGINS is unset or "*") may call the API.
var allowedOrigins = (builder.Configuration["CORS_ALLOWED_ORIGINS"] ?? "*")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
{
    if (allowedOrigins.Length == 0 || allowedOrigins.Contains("*"))
    {
        policy.AllowAnyOrigin();
    }
    else
    {
        policy.WithOrigins(allowedOrigins);
    }

    // Date lets the UI align its countdown with the server clock.
    policy.AllowAnyHeader().AllowAnyMethod().WithExposedHeaders("Date");
}));

// Optional abuse protection for a public deployment: at most RATE_LIMIT_WRITES_PER_MINUTE writes
// (POST/DELETE) per client IP per minute. Off by default (0), so local runs and automated
// concurrency tests are never throttled. Behind a proxy also set
// ASPNETCORE_FORWARDEDHEADERS_ENABLED=true so the real client IP is used.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = (context, _) =>
        new ValueTask(Errors.TooManyRequests().ToResult().ExecuteAsync(context.HttpContext));
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(http =>
    {
        var writesPerMinute = http.RequestServices.GetRequiredService<IConfiguration>()
            .GetValue("RATE_LIMIT_WRITES_PER_MINUTE", 0);
        var method = http.Request.Method;
        if (writesPerMinute <= 0 || HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method))
        {
            return RateLimitPartition.GetNoLimiter("unlimited");
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            $"{writesPerMinute}:{http.Connection.RemoteIpAddress}",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = writesPerMinute,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
            });
    });
});

var app = builder.Build();

// CORS first, so its headers are on every response, including errors.
app.UseCors();
app.UseExceptionHandler();
app.UseStatusCodePages();

// API responses are live data: never cached, never content-sniffed.
app.Use((context, next) =>
{
    context.Response.OnStarting(() =>
    {
        context.Response.Headers.XContentTypeOptions = "nosniff";
        context.Response.Headers.CacheControl = "no-store";
        return Task.CompletedTask;
    });
    return next(context);
});

// When hosted behind a same-origin "/api" prefix (Vercel), strip it. The documented paths
// (/classes, /holds, /me/holds) keep working unchanged.
app.UsePathBase("/api");
app.UseRouting();

app.UseRateLimiter();

app.MapGet("/health", async (AdmissionDbContext db, CancellationToken cancellationToken) =>
    await db.Database.CanConnectAsync(cancellationToken)
        ? Results.Ok(new { status = "ok" })
        : Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "Database unreachable"))
    .ExcludeFromDescription();

app.MapClassEndpoints();
app.MapHoldEndpoints();

await app.InitializeDatabaseAsync();
await app.RunAsync();

/// <summary>Entry point; public so the integration tests can host the app.</summary>
public partial class Program;
