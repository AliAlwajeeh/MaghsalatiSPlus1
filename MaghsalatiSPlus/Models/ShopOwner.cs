// في: Models/ShopOwner.cs
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic; // مهم لإضافة قوائم العلاقات

namespace MaghsalatiSPlus.Models
{
    // يرث من IdentityUser للحصول على Id, Email, PasswordHash, PhoneNumber
    public class ShopOwner : IdentityUser
    {
        public string ShopName { get; set; }
        public string? Location { get; set; }

        // بيانات صورة البروفايل سيتم تخزينها هنا
        public byte[]? ProfileImageData { get; set; }

        // --- علاقات ---
        // كل صاحب محل لديه قائمة من العملاء
        public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
        // وكل صاحب محل لديه قائمة من الأقسام
        public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
    }
}