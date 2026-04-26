using CustomerManagement.Api.Models;
using CustomerManagement.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Log environment
Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");

// Register services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<CustomerService>();

builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings"));

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthorization();

// Endpoints
app.MapGet("/", () => Results.Ok(new
{
    message = "Customer Management API is running"
}));

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy"
}));

app.MapGet("/env", () => Results.Ok(new
{
    Environment = app.Environment.EnvironmentName
}));

app.MapGet("/config", (IConfiguration config) => Results.Ok(new
{
    AppName = config["AppSettings:AppName"],
    BaseUrl = config["AppSettings:BaseUrl"]
}));

app.MapControllers();

app.Run();
