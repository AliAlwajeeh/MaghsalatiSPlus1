// في: Controllers/SettingsController.cs

using Microsoft.AspNetCore.Mvc;

namespace MaghsalatiSPlus.WebMVC.Controllers
{
    public class SettingsController : Controller
    {
        public IActionResult Index()
        {
            // يعرض الصفحة الرئيسية للإعدادات التي تحتوي على روابط
            return View();
        }

        // GET: /Settings/Profile
        [HttpGet]
        public IActionResult Profile()
        {
            // يعرض نموذج تعديل الملف الشخصي فارغًا مؤقتًا
            return View(new ProfileViewModel());
        }

        // POST: /Settings/Profile
        [HttpPost]
        public IActionResult Profile(ProfileViewModel model)
        {
            // TODO: منطق إرسال البيانات المحدثة إلى الـ API
            // سنبني هذا بعد إعادة تفعيل المصادقة

            return View(model);
        }
    }
}