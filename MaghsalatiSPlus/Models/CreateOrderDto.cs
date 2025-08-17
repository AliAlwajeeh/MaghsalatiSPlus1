using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace MaghsalatiSPlus.Models
{
    public class CreateOrderDto
    {
        public int CustomerId { get; set; }

        // الأصناف يتم إرسالها كنص JSON بسبب الصور
        public string OrderItemsJson { get; set; }

        // الصور يتم إرسالها كملفات منفصلة
        public List<IFormFile>? ItemImages { get; set; }
    }
}