// في ملف: Models/OrderViewModel.cs

using System;

namespace MaghsalatiSPlus.WebMVC.Models
{
    // هذا النموذج يمثل البيانات التي سنعرضها عن "الطلب الواحد"
    // في صفحات القوائم والتفاصيل.
    public class OrderViewModel
    {
        public int Id { get; set; }

        public string CustomerName { get; set; }

        public DateTime OrderDate { get; set; }

        public string Status { get; set; }
        public int CustomerId { get; set; }

        public decimal TotalAmount { get; set; }

        // يمكننا إضافة قائمة الأصناف هنا إذا أردنا عرضها في التفاصيل
         public List<OrderItemViewModel> OrderItems { get; set; }
    }
}