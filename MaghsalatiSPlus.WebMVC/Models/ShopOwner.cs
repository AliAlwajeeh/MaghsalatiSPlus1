// في ملف: Models/ShopOwner.cs

using Microsoft.AspNetCore.Identity; // مكتبة ضرورية

namespace MaghsalatiSPlus.WebMVC.Models
{
    // يجب أن يرث من IdentityUser
    public class ShopOwner : IdentityUser
    {
        // يمكنك إضافة أي خصائص إضافية هنا لاحقًا إذا أردت
        public string ShopName { get; set; }
    }
}