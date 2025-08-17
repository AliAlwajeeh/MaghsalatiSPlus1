// İí: Program.cs (ãÔÑæÚ MaghsalatiSPlus.WebMVC)

using MaghsalatiSPlus.WebMVC.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// 1) ÊÓÌíá ÇáÎÏãÇÊ

// MVC
builder.Services.AddControllersWithViews();

// ÇáÌáÓÇÊ
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ÇáãÕÇÏŞÉ ÈÇáßæßíÒ + ÇáÊİæíÖ
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Home/Error";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

// HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// ŞÑÇÁÉ ÚäæÇä ÇáÜ API ãä ÇáÅÚÏÇÏÇÊ
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
                 ?? throw new InvalidOperationException("ApiSettings:BaseUrl is missing");

// HttpClient ãõÓãøì ãÚ BaseAddress ãä ÇáÅÚÏÇÏÇÊ (íõÓÊÎÏã ÏÇÎá ApiClientService)
builder.Services.AddHttpClient("API", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);               // ãËÇá: https://localhost:7161
    client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
    client.Timeout = TimeSpan.FromSeconds(20);
});

// ÎÏãÉ ÇÓÊåáÇß ÇáÜ API ÇáÚÇãÉ
builder.Services.AddScoped<ApiClientService>();

// (ÌÏíÏ) ÑÈØ ÅÚÏÇÏÇÊ ÇáæÇÌåÉ UI áÇÓÊÎÏÇã ShopOwnerId ÚäÏ ÊÚØíá ÇáÃãÇä
// ÖÚ İí appsettings.json ŞÓã "AppUi": { "ShopOwnerId": "owner-123" } ÚäÏ ÇáÍÇÌÉ
builder.Services.Configure<AppUiOptions>(builder.Configuration.GetSection("AppUi"));

// (ÌÏíÏ) Úãíá Typed ááÃŞÓÇã Åä ÑÛÈÊ ÈÇÓÊÎÏÇãå ãÓÊŞÈáÇğ (ÇÎÊíÇÑí¡ áßäå ãİíÏ)
// NOTE: ÅĞÇ ßäÊ ÊÚÊãÏ İŞØ Úáì ApiClientService íãßäß ÇáÅÈŞÇÁ Úáíå ÈÏæä ÇÓÊÎÏÇã åĞÇ ÇáÚãíá.
builder.Services.AddHttpClient<CategoriesApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
    client.Timeout = TimeSpan.FromSeconds(20);
});

// 2) ÈäÇÁ ÇáÊØÈíŞ
var app = builder.Build();

// 3) ÎØ ÇáÃäÇÈíÈ (Pipeline)

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ÇáÌáÓÇÊ
app.UseSession();

// ÇáãÕÇÏŞÉ æÇáÊİæíÖ
app.UseAuthentication();
app.UseAuthorization();

// ãÓÇÑ ÇİÊÑÇÖí ááÜ Controllers
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 4) ÊÔÛíá ÇáÊØÈíŞ
app.Run();


// ---------------- ÃäæÇÚ/ÎÏãÇÊ ÇÎÊíÇÑíÉ ÏÇÚãÉ ----------------
// Åä áã Êßä ŞÏ ÃäÔÃÊ åĞå ÇáÃäæÇÚ İí ãáİÇÊ ãÓÊŞáÉ¡ íãßäß ÅÈŞÇÄåÇ åäÇ áÊİÇÏí ÃÎØÇÁ ÇáÊÌãíÚ.
// íõİÖá áÇÍŞğÇ äŞáåÇ áãáİÇÊåÇ (Models/Services) ááÍİÇÙ Úáì ÊäÙíã ÇáãÔÑæÚ.

public class AppUiOptions
{
    // íõÓÊÎÏã ßÈÏíá ãÄŞÊ ÚäÏ ÊÚØíá ÇáÃãÇä áÊãÑíÑ ShopOwnerId Åáì API
    public string? ShopOwnerId { get; set; }
}

// Úãíá ãÈÓØ ááÃŞÓÇã (ÇÎÊíÇÑí) — Åä áã ÊÓÊÎÏãå¡ íãßäß ÍĞİå
public class CategoriesApiClient
{
    private readonly HttpClient _http;
    public CategoriesApiClient(HttpClient http) => _http = http;

    private static string Q(string ownerId) => $"?shopOwnerId={Uri.EscapeDataString(ownerId)}";

    public async Task<List<MaghsalatiSPlus.WebMVC.Models.CategoryViewModel>> GetAllAsync(string ownerId)
    {
        var res = await _http.GetAsync($"/api/Categories{Q(ownerId)}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<MaghsalatiSPlus.WebMVC.Models.CategoryViewModel>>() ?? new();
    }

    public async Task<MaghsalatiSPlus.WebMVC.Models.CategoryViewModel?> GetByIdAsync(string ownerId, int id)
    {
        var res = await _http.GetAsync($"/api/Categories/{id}{Q(ownerId)}");
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<MaghsalatiSPlus.WebMVC.Models.CategoryViewModel>();
    }

    public async Task<int> CreateAsync(MaghsalatiSPlus.WebMVC.Models.CategoryCreateUpdateDto dto)
    {
        var res = await _http.PostAsJsonAsync($"/api/Categories", dto);
        res.EnsureSuccessStatusCode();
        var created = await res.Content.ReadFromJsonAsync<MaghsalatiSPlus.WebMVC.Models.CategoryViewModel>();
        return created?.Id ?? 0;
    }

    public async Task UpdateAsync(int id, MaghsalatiSPlus.WebMVC.Models.CategoryCreateUpdateDto dto, string ownerId)
    {
        var res = await _http.PutAsJsonAsync($"/api/Categories/{id}{Q(ownerId)}", dto);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(string ownerId, int id)
    {
        var res = await _http.DeleteAsync($"/api/Categories/{id}{Q(ownerId)}");
        res.EnsureSuccessStatusCode();
    }
}
