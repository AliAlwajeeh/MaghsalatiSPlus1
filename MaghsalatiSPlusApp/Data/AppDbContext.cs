// في: Data/AppDbContext.cs

using MaghsalatiSPlusApp.Models; // انتبه لاسم المشروع
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace MaghsalatiSPlusApp.Data // انتبه لاسم المشروع
{
    public class AppDbContext : IdentityDbContext<ShopOwner>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // --- تعريف كل الجداول التي سيتم إنشاؤها ---
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        // --- إعدادات إضافية (مهم جدًا) ---
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // تحديد دقة الأعمدة المالية
            builder.Entity<Order>().Property(p => p.TotalAmount).HasColumnType("decimal(18,2)");
            builder.Entity<OrderItem>().Property(p => p.Price).HasColumnType("decimal(18,2)");
        }
    }
}