using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace UrFuServerPersons.Presentation.Middleware;

// Логгер можно написать через IMiddleware и в нем  await next.Invoke(context);

public class BusinessExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is { } businessException)
        {
            var response = context.HttpContext.Response;
            response.StatusCode = 400;
            context.ExceptionHandled = true;
            context.Result = new ObjectResult(businessException.Message);
        }
    }
}