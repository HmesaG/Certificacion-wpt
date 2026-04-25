using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Infrastructure.Services;
using FacturacionDGII.Infrastructure.Data;
using FacturacionDGII.Api.BackgroundServices;
using FacturacionDGII.Api.Middleware;
using FacturacionDGII.Api.Options;
using FacturacionDGII.Core.Models;
using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.Extensions.Http;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);

// Register encoding provider for ISO-8859-1
System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ─────────────────────────────────────────────────────────
// Configuración
// ─────────────────────────────────────────────────────────
builder.Services.Configure<DgiiOptions>(builder.Configuration.GetSection("DgiiConfig"));
builder.Services.Configure<SecurityOptions>(builder.Configuration.GetSection(SecurityOptions.SectionName));
builder.Services.Configure<SimulationOptions>(builder.Configuration.GetSection("Simulation"));

// ─────────────────────────────────────────────────────────
// HTTP Client resiliente con Polly
// → Reintentos exponenciales: 2s, 4s, 8s ante errores 5XX / timeouts
// → Circuit Breaker: corta tráfico 60s si hay 5 fallos seguidos
// ─────────────────────────────────────────────────────────
builder.Services.AddHttpClient("DgiiClient", client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddPolicyHandler(HttpPolicyExtensions
    .HandleTransientHttpError()
    .WaitAndRetryAsync(
        retryCount: 3,
        sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
        onRetry: (outcome, timespan, retryAttempt, context) =>
        {
            var logger = builder.Services.BuildServiceProvider().GetService<ILoggerFactory>()?.CreateLogger("Polly");
            logger?.LogWarning(
                "[Polly] Retry #{RetryAttempt} → esperando {WaitSeconds}s. Causa: {Cause}",
                retryAttempt, timespan.TotalSeconds,
                outcome.Exception?.Message ?? outcome.Result?.StatusCode.ToString());
        }))
.AddPolicyHandler(HttpPolicyExtensions
    .HandleTransientHttpError()
    .CircuitBreakerAsync(
        handledEventsAllowedBeforeBreaking: 5,
        durationOfBreak: TimeSpan.FromSeconds(60)));

// ─────────────────────────────────────────────────────────
// Inyección de Dependencias
// ─────────────────────────────────────────────────────────
builder.Services.AddSingleton<IDgiiHttpClient, DgiiHttpClientService>(); // usando named "DgiiClient"
builder.Services.AddSingleton<ITokenService, DgiiTokenService>();        // Singleton: caché de token global
if (OperatingSystem.IsWindows())
{
    builder.Services.AddSingleton<ICertificatePasswordProtector, CertificatePasswordProtector>();
}
builder.Services.AddSingleton<IDgiiXmlSigner, DgiiXmlSignerService>(); // Singleton: sin estado mutable
builder.Services.AddScoped<IECFService, ECFService>();
builder.Services.AddScoped<IExcelMappingService, ExcelMappingService>();
builder.Services.AddScoped<IRfceDocumentService, RfceDocumentService>();
builder.Services.AddScoped<IAcecfDocumentService, AcecfDocumentService>();
builder.Services.AddSingleton<ISendLogService, FileSendLogService>();
builder.Services.AddSingleton<IStorageService, FileSystemStorageService>();
builder.Services.AddHostedService<EcfPollingBackgroundService>();

// ─────────────────────────────────────────────────────────
// Base de Datos
// ─────────────────────────────────────────────────────────
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// HAL-006: CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5000", "https://localhost:5001", "http://localhost:5254")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var protector = scope.ServiceProvider.GetRequiredService<ICertificatePasswordProtector>();
    db.Database.Migrate();
    var empresasConPassword = db.Empresas
        .Where(e => !string.IsNullOrWhiteSpace(e.CertificatePassword))
        .ToList();

    foreach (var empresa in empresasConPassword)
    {
        try
        {
            if (!protector.NeedsReprotection(empresa.CertificatePassword))
            {
                continue;
            }

            string plainPassword = protector.Unprotect(empresa.CertificatePassword)!;
            empresa.CertificatePassword = protector.Protect(plainPassword);
            empresa.FechaModificacion = DateTime.UtcNow;
        }
        catch (Exception ex) when (ex is CryptographicException || ex is InvalidOperationException || ex is FormatException)
        {
            logger.LogWarning(
                ex,
                "No se pudo reproteger la contrasena del certificado para Empresa ID={EmpresaId}.",
                empresa.Id);
        }
    }

    if (db.ChangeTracker.HasChanges())
    {
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HAL-001: Validación de seguridad crítica
var securityOptions = app.Configuration.GetSection("Security").Get<SecurityOptions>();
if (!app.Environment.IsDevelopment())
{
    if (string.IsNullOrWhiteSpace(securityOptions?.ApiKey))
    {
        throw new InvalidOperationException("CRITICAL SECURITY ERROR: 'Security:ApiKey' is not configured. The application cannot start in non-development environments without a valid API Key.");
    }
    
    if (string.IsNullOrWhiteSpace(securityOptions?.AdminApiKey))
    {
        throw new InvalidOperationException("CRITICAL SECURITY ERROR: 'Security:AdminApiKey' is not configured. Sensitive administrative endpoints require a valid Admin API Key.");
    }

    if (string.IsNullOrWhiteSpace(securityOptions?.CertificatePasswordProtectionKey))
    {
        throw new InvalidOperationException("CRITICAL SECURITY ERROR: 'Security:CertificatePasswordProtectionKey' is not configured. Certificates cannot be protected/unprotected without this key.");
    }
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseDefaultFiles();

app.UseCors("LocalFrontend");

app.UseMiddleware<ApiKeyProtectionMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();
