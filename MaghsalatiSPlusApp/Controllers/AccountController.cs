using MaghsalatiSPlus.WebMVC.Services;
using MaghsalatiSPlusApp.Models;
using Microsoft.AspNetCore.Mvc;

public class AccountController : Controller
{
    private readonly ApiClientService _apiService;

    public AccountController(ApiClientService apiService) { _apiService = apiService; }

    // GET: /Account/Register
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (success, error) = await _apiService.RegisterAsync(model);

        if (success)
        {
            // تم التسجيل بنجاح، يمكنك توجيهه لصفحة "تم التسجيل" أو الدخول
            return RedirectToAction("Login");
        }
        else
        {
            ModelState.AddModelError(string.Empty, $"فشل إنشاء الحساب: {error}");
            return View(model);
        }
    }

    // ... دالة تسجيل الدخول (سيتم بناؤها لاحقًا) ...
}