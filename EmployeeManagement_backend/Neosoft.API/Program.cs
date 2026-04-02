using System.Text.Json;
using Neosoft.API.Filters;
using Neosoft.DataAccess.Helper;
using Neosoft.DataAccess.IRepository;
using Neosoft.DataAccess.Repository;
using Neosoft.Application.IService;
using Neosoft.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Filters
builder.Services.AddScoped<ApiExceptionFilter>();

// Controllers
builder.Services.AddControllers(options =>
{
    options.Filters.AddService<ApiExceptionFilter>();
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Caching
builder.Services.AddMemoryCache();
builder.Services.AddResponseCaching();

// DI
builder.Services.AddSingleton<SqlHelper>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IExceptionLogRepository, ExceptionLogRepository>();
builder.Services.AddScoped<IExceptionLoggingService, ExceptionLoggingService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseResponseCaching();
app.UseCors("AllowAngular");
app.UseAuthorization();

app.MapControllers();

app.Run();