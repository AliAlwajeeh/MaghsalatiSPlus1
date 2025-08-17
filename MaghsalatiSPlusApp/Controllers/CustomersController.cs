// في: Controllers/CustomersController.cs

using MaghsalatiSPlusApp.Data;
using MaghsalatiSPlusApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace MaghsalatiSPlusApp.Controllers
{
    // [Authorize] <-- تم حذف سمة الحماية
    public class CustomersController : Controller
    {
        private readonly AppDbContext _context;

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

        // --- عرض كل العملاء ---
        // GET: Customers
        public async Task<IActionResult> Index()
        {
            var customers = await _context.Customers.Include(c => c.ShopOwner).ToListAsync();
            return View(customers);
        }

        // --- عرض تفاصيل عميل واحد ---
        // GET: Customers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var customer = await _context.Customers
                .Include(c => c.ShopOwner)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (customer == null) return NotFound();

            return View(customer);
        }

        // --- عرض صفحة إنشاء عميل جديد ---
        // GET: Customers/Create
        public IActionResult Create()
        {
            // تجهيز قائمة منسدلة بكل أصحاب المتاجر المسجلين
            // نستخدم ShopName للعرض ليكون أوضح
            ViewData["ShopOwnerId"] = new SelectList(_context.Users, "Id", "ShopName");
            return View();
        }

        // --- إنشاء عميل جديد ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,PhoneNumber,ShopOwnerId")] Customer customer)
        {
            // بما أنه لا يوجد مستخدم مسجل، يجب أن يتم إرسال ShopOwnerId من النموذج
            if (ModelState.IsValid)
            {
                _context.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ShopOwnerId"] = new SelectList(_context.Users, "Id", "ShopName", customer.ShopOwnerId);
            return View(customer);
        }

        // --- عرض صفحة تعديل عميل ---
        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            ViewData["ShopOwnerId"] = new SelectList(_context.Users, "Id", "ShopName", customer.ShopOwnerId);
            return View(customer);
        }

        // --- معالجة تعديل العميل ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,PhoneNumber,ShopOwnerId")] Customer customer)
        {
            if (id != customer.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await CustomerExists(customer.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));

            }
            ViewData["ShopOwnerId"] = new SelectList(_context.Users, "Id", "ShopName", customer.ShopOwnerId);
            return View(customer);
        }

        // --- عرض صفحة تأكيد الحذف ---
        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var customer = await _context.Customers
                .Include(c => c.ShopOwner)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (customer == null) return NotFound();

            return View(customer);
        }

        // --- معالجة الحذف ---
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> CustomerExists(int id)
        {
            return await _context.Customers.AnyAsync(e => e.Id == id);
        }
    }
}