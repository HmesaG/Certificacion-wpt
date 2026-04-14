using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Infrastructure.Services;
using FacturacionDGII.Infrastructure.Data;
using FacturacionDGII.Api.BackgroundServices;
using FacturacionDGII.Core.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register encoding provider for ISO-8859-1
System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Add services to the container.
builder.Services.AddHttpClient();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuration
builder.Services.Configure<DgiiOptions>(builder.Configuration.GetSection("DgiiConfig"));

// Dependency Injection
// Fase 6: Servicios especializados extraídos de ECFService
builder.Services.AddScoped<ITokenService, DgiiTokenService>();      // Scoped: caché de token por request/scope
builder.Services.AddSingleton<IDgiiXmlSigner, DgiiXmlSignerService>(); // Singleton: sin estado mutable
builder.Services.AddScoped<IECFService, ECFService>();
builder.Services.AddScoped<IExcelMappingService, ExcelMappingService>();
builder.Services.AddScoped<IRfceDocumentService, RfceDocumentService>();
builder.Services.AddScoped<IAcecfDocumentService, AcecfDocumentService>();
builder.Services.AddSingleton<ISendLogService, FileSendLogService>();
builder.Services.AddSingleton<IStorageService, FileSystemStorageService>();
builder.Services.AddHostedService<EcfPollingBackgroundService>();

// Database Configuration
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
