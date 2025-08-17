// في: Models/CreateCustomerDtoWithId.cs

using System.ComponentModel.DataAnnotations;

namespace MaghsalatiSPlus.Models
{
    public class CreateCustomerDtoWithId
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        // هذا الحقل ضروري الآن لأننا لا نستخدم مستخدمًا مسجلاً
        [Required]
        public string ShopOwnerId { get; set; }
    }
}