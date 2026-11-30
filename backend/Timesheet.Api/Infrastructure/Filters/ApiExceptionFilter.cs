using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Timesheet.Api.Infrastructure.Filters;

public class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _logger;

    public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        var ex = context.Exception;
        _logger.LogError(ex, "Unhandled exception: {Path}", context.HttpContext.Request.Path);

        context.Result = ex switch
        {
            BusinessException b => new BadRequestObjectResult(new
            {
                Code = "Business",
                b.Message
            }),

            ConcurrencyException c => new ConflictObjectResult(new
            {
                Code = "Conflict",
                c.Message
            }),

            NotFoundException n => new NotFoundObjectResult(new
            {
                Code = "NotFound",
                n.Message
            }),

            FluentValidation.ValidationException v => new BadRequestObjectResult(new
            {
                Code = "Validation",
                Message = "Ошибка валидации",
                Errors = v.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key ?? "(общее)",
                        g => g.Select(e => e.ErrorMessage).ToArray())
            }),

            _ => new ObjectResult(new
            {
                Code = "Internal",
                Message = "Внутренняя ошибка сервера"
            }) { StatusCode = 500 }
        };

        context.ExceptionHandled = true;
    }
}

public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}

public class ConcurrencyException : Exception
{
    public ConcurrencyException(string message) : base(message) { }
}

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}