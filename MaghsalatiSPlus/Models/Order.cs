// في: Models/Order.cs
using System;
using System.Collections.Generic;

namespace MaghsalatiSPlus.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; } // سيتم حسابه من مجموع أسعار الأصناف

        // لربط الطلب بالعميل
        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; }

        // كل طلب يحتوي على قائمة من الأصناف
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}