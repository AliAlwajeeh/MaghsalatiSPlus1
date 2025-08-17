// في: Controllers/SupportController.cs

using Microsoft.AspNetCore.Mvc;

namespace MaghsalatiSPlus.WebMVC.Controllers
{
    public class SupportController : Controller
    {
        // GET: /Support/Chat
        public IActionResult Chat()
        {
            // فقط يعرض صفحة الشات الثابتة
            return View();
        }

        // POST: /Support/SendMessage
        [HttpPost]
        public IActionResult SendMessage(string message)
        {
            // TODO: منطق إرسال الرسالة إلى الـ API (الذي بدوره يتحدث مع AI)
            // مؤقتًا، سنرجع ردًا وهميًا

            var botResponse = $"لقد تلقينا رسالتك: '{message}'";
            return Json(new { response = botResponse });
        }
    }
}