// في: Models/RegisterViewModel.cs
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace MaghsalatiSPlusApp.Models
{
    public class RegisterViewModel
    {
        [Required][EmailAddress] public string Email { get; set; }
        [Required][DataType(DataType.Password)] public string Password { get; set; }
        [DataType(DataType.Password)][Compare("Password")] public string ConfirmPassword { get; set; }
        [Required] public string ShopName { get; set; }
        [Required] public string PhoneNumber { get; set; }
        public string? Location { get; set; }
        public IFormFile? ProfileImageFile { get; set; }
    }
}