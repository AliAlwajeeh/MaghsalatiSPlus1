// في: Services/ApiClientService.cs

using MaghsalatiSPlusApp.Models;

namespace MaghsalatiSPlus.WebMVC.Services
{
    public class ApiClientService
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly string _baseApiUrl;

        public ApiClientService(IHttpClientFactory clientFactory, IConfiguration configuration)
        {
            _clientFactory = clientFactory;
            _baseApiUrl = configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7001";
        }

        // --- 1. دوال الحسابات (Account) ---
        public async Task<(bool Success, string ErrorMessage)> RegisterAsync(RegisterViewModel model)
        {
            var client = _clientFactory.CreateClient();
            using var content = new MultipartFormDataContent();

            content.Add(new StringContent(model.Email), "email");
            content.Add(new StringContent(model.Password), "password");
            content.Add(new StringContent(model.ShopName), "shopName");
            // ... أضف أي حقول أخرى هنا ...
            if (model.ProfileImageFile != null)
            {
                var streamContent = new StreamContent(model.ProfileImageFile.OpenReadStream());
                content.Add(streamContent, "ProfileImageFile", model.ProfileImageFile.FileName);
            }

            var response = await client.PostAsync($"{_baseApiUrl}/api/Accounts/register", content);

            if (response.IsSuccessStatusCode)
            {
                return (true, string.Empty);
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, error);
            }
        }

        // ... سنضيف دالة تسجيل الدخول عندما نعيد تفعيل الأمان ...

        // --- 2. دوال العملاء (Customers) ---
        public async Task<bool> CreateCustomerAsync(CreateCustomerDto customer)
        {
            var client = _clientFactory.CreateClient();
            var response = await client.PostAsJsonAsync($"{_baseApiUrl}/api/customers", customer);
            return response.IsSuccessStatusCode;
        }

        // --- 3. دوال الطلبات (Orders) ---
        public async Task<(bool Success, string ErrorMessage)> CreateOrderAsync(CreateOrderViewModel model)
        {
            var client = _clientFactory.CreateClient();
            using var content = new MultipartFormDataContent();

            // ... منطق بناء الطلب multipart/form-data وإرساله إلى الـ API

            var response = await client.PostAsync($"{_baseApiUrl}/api/Orders", content);

            if (response.IsSuccessStatusCode)
            {
                return (true, string.Empty);
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, error);
            }
        }

        public async Task LoginAsync(LoginViewModel model)
        {
            throw new NotImplementedException();
        }
    }
}