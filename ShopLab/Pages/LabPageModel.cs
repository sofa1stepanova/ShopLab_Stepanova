using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MongoDB.Driver;
using ShopLab.Services;
namespace ShopLab.Pages;
public class LabPageModel : PageModel {
    public string? Error { get; protected set; }
    protected bool Handle(Exception ex) {
        Error = ex switch {
            ExerciseNotImplementedException => ex.Message,
            ValidationException => ex.Message,
            MongoException or TimeoutException => "MongoDB недоступна или операция не выполнена. Проверьте запуск сервера и подключение в Compass. Подробности — в консоли приложения.",
            _ => null
        };
        if (Error is null) return false;
        if (ex is MongoException or TimeoutException) Console.Error.WriteLine(ex.Message);
        return true;
    }
}
