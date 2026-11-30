using FluentValidation;
using MediatR;
using Microsoft.OpenApi.Models;
using Timesheet.Api.Infrastructure.Behaviors;
using Timesheet.Api.Infrastructure.Data;
using Timesheet.Api.Infrastructure.Extensions;
using Timesheet.Api.Infrastructure.Filters;
using Timesheet.Api.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Настройка логирования для отладки
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

// Настройка MongoDB
builder.Services.ConfigureMongoDb(builder.Configuration);

// Регистрация сервисов
builder.Services.AddScoped<IEmployeeRateService, EmployeeRateService>();
builder.Services.AddScoped<IPeriodService, PeriodService>();

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Pipeline-поведение валидации
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// Controllers + фильтр ошибок
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiExceptionFilter>();
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Timesheet API", Version = "v1" });
});

// CORS для фронтенда
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Инициализация БД и индексов с передачей CancellationToken
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MongoDbContext>();
    var lifetime = scope.ServiceProvider.GetRequiredService<IHostApplicationLifetime>();
    var initLogger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
        .CreateLogger("DbInitializer");
    await DbInitializer.InitializeAsync(dbContext, lifetime.ApplicationStopping, initLogger);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();