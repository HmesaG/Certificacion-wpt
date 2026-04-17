using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Infrastructure.Services;
using FacturacionDGII.Infrastructure.Data;
using FacturacionDGII.Api.BackgroundServices;
using FacturacionDGII.Core.Models;
using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.Extensions.Http;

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
            // El logger no está disponible aquí directamente, pero Polly registra internamente
            Console.WriteLine($"[Polly] Retry #{retryAttempt} → esperando {timespan.TotalSeconds}s. " +
                              $"Causa: {outcome.Exception?.Message ?? outcome.Result?.StatusCode.ToString()}");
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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthorization();

app.MapControllers();

app.Run();
