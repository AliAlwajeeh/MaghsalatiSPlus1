// في: Models/CreateOrderViewModel.cs
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace MaghsalatiSPlusApp.Models
{
    public class CreateOrderViewModel
    {
        public int CustomerId { get; set; }
        public List<CreateOrderItemViewModel> OrderItems { get; set; } = new List<CreateOrderItemViewModel>();
    }
}