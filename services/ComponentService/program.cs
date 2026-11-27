using ComponentService.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);


// Logging or Monitoring files

builder.Host.UseSerilog((context, config) => config

    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
        .WriteTo.File(
        Path.Combine(builder.Environment.ContentRootPath, "logs", "componentservice-.log"),
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14));



// Database Connections

builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Controllers

builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSerilogRequestLogging();

app.UseSwagger();
app.UseSwaggerUI();


app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy", service = "ComponentService" }));

app.Run();