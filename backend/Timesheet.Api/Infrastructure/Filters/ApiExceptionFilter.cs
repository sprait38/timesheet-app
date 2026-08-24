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
        // Логируем полную ошибку
        _logger.LogError(context.Exception, "Unhandled exception occurred");

        var response = new
        {
            Code = "Error",
            Message = context.Exception.Message,
            Details = context.Exception.InnerException?.Message
        };

        context.Result = context.Exception switch
        {
            BusinessException => new BadRequestObjectResult(response),
            ConcurrencyException => new ConflictObjectResult(response),
            NotFoundException => new NotFoundObjectResult(response),
            _ => new ObjectResult(response) { StatusCode = 500 }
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