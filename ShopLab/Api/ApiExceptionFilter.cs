using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MongoDB.Driver;
using ShopLab.Services;
namespace ShopLab.Api;

// Фильтр применяется к API; обработка ошибок учебных Razor Pages сохранена.
public class ApiExceptionFilter(ILogger<ApiExceptionFilter> logger) : IExceptionFilter {
    public void OnException(ExceptionContext context) {
        if (context.ActionDescriptor is not Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor action
            || action.ControllerTypeInfo.AsType() != typeof(ProductsController)) return;
        var error = context.Exception;
        ProblemDetails problem;
        if (error is ValidationException) {
            problem = new ValidationProblemDetails(new Dictionary<string, string[]> { ["request"] = [error.Message] }) {
                Status = 400, Title = "Ошибка проверки данных"
            };
        } else if (error is ExerciseNotImplementedException) {
            problem = new ProblemDetails { Status = 501, Title = "Учебное задание ещё не выполнено", Detail = error.Message };
        } else if (error is MongoException or TimeoutException) {
            logger.LogWarning(error, "MongoDB operation failed");
            problem = new ProblemDetails { Status = 503, Title = "MongoDB недоступна", Detail = "Проверьте запуск MongoDB и раздел Mongo в настройках приложения." };
        } else {
            logger.LogError(error, "Unhandled API error");
            problem = new ProblemDetails { Status = 500, Title = "Внутренняя ошибка API" };
        }
        problem.Instance = context.HttpContext.Request.Path;
        var result = new ObjectResult(problem) { StatusCode = problem.Status };
        result.ContentTypes.Add("application/problem+json");
        context.Result = result;
        context.ExceptionHandled = true;
    }
}
