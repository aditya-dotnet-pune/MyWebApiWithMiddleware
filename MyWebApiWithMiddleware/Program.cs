using Serilog;
using MyWebApiWithMiddleware.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Read Serilog config from appsettings.json
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog(); // replace built-in logger with Serilog

builder.Services.AddControllers();

// (Optional) add swagger for testing
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Use Serilog request logging (automatic request logging middleware)
app.UseSerilogRequestLogging(); // logs HTTP requests and responses summary

// Add our custom exception middleware early in pipeline so it catches exceptions from later middleware/controllers
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
