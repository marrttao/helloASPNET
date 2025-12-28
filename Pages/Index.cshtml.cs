using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace helloASPNET.Pages;

public class IndexModel : PageModel
{
    // Публічні властивості, доступні в Razor-сторінці
    public string Date { get; private set; }
    public string Message { get; private set; }

    // Заповнюємо дані при GET-запиті
    public void OnGet()
    {
        Date = DateTime.Now.ToString("dd.MM.yyyy");
        Message = "Привіт! Це тестове повідомлення.";
    }
}