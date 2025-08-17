// ›Ì: Program.cs
// ·„‘—Ê⁄ MaghsalatiSPlusApp (MVC)

// --- 1. Usings ---
using MaghsalatiSPlusApp.Data;
using MaghsalatiSPlusApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// --- Â–Â ÂÌ «·≈÷«›«  «·„Â„… ·Õ· «·√Œÿ«¡ ---
// Ì÷Ì› «·œ«·… AddDbContext<T> Ê UseSqlServer()
using Microsoft.Extensions.DependencyInjection;
// Ì÷Ì› «·œ«·… AddDefaultIdentity<T>()
using Microsoft.AspNetCore.Identity.UI;


// --- 2. The Builder ---
var builder = WebApplication.CreateBuilder(args);

// --- 3. Service Configuration ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<ShopOwner>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddControllersWithViews();


// --- 4. Build the App ---
var app = builder.Build();

// --- 5. Middleware Pipeline ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();


// --- 6. Run the App ---
app.Run();