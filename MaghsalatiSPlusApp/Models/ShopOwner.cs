// في Models/ShopOwner.cs
using Microsoft.AspNetCore.Identity; // تأكد من وجود هذا السطر

namespace MaghsalatiSPlusApp.Models
{
    public class ShopOwner : IdentityUser // <-- تأكد من وجود ": IdentityUser"
    {
        public string ShopName { get; set; }
        public string? Location
        {
            get; set;
        }
        public byte[]? ProfileImageData { get; set; }

        public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
        public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
    }
}