// في: Controllers/CategoriesController.cs

using MaghsalatiSPlusApp.Data;
using MaghsalatiSPlusApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering; // ضروري لـ SelectList
using System.Collections.Generic; // ضروري لـ List<>

namespace MaghsalatiSPlusApp.Controllers
{
    // [Authorize] <-- تم حذف سمة الحماية
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }


        // --- عرض كل الأقسام ---
        // GET: Categories
        public async Task<IActionResult> Index()
        {
            // يجلب كل الأقسام مع معلومات صاحبها
            var categories = await _context.Categories.Include(c => c.ShopOwner).ToListAsync();
            return View(categories);
        }

        // --- عرض تفاصيل قسم واحد ---
        // GET: Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var category = await _context.Categories
                .Include(c => c.ShopOwner)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (category == null) return NotFound();

            return View(category);

        }

        // --- عرض صفحة إنشاء قسم جديد ---
        // GET: Categories/Create
        public IActionResult Create()
        {
            // تجهيز قائمة منسدلة بكل أصحاب المتاجر المسجلين
            ViewData["ShopOwnerId"] = new SelectList(_context.Users, "Id", "ShopName");
            return View();
        }

        // --- إنشاء قسم جديد ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,ShopOwnerId")] Category category)
        {
            // ملاحظة: بما أنه لا يوجد مستخدم مسجل، يجب على المستخدم اختيار صاحب المتجر يدوياً من القائمة
            if (ModelState.IsValid)
            {
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ShopOwnerId"] = new SelectList(_context.Users, "Id", "ShopName", category.ShopOwnerId);
            return View(category);
        }

        // --- عرض صفحة تعديل قسم ---
        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            ViewData["ShopOwnerId"] = new SelectList(_context.Users, "Id", "ShopName", category.ShopOwnerId);
            return View(category);
        }

        // --- معالجة تعديل القسم ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,ShopOwnerId")] Category category)
        {
            if (id != category.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await CategoryExists(category.Id))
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
            ViewData["ShopOwnerId"] = new SelectList(_context.Users, "Id", "ShopName", category.ShopOwnerId);
            return View(category);
        }

        // --- عرض صفحة تأكيد الحذف ---
        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var category = await _context.Categories
                .Include(c => c.ShopOwner)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (category == null) return NotFound();

            return View(category);
        }

        // --- معالجة الحذف ---
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> CategoryExists(int id)
        {
            return await _context.Categories.AnyAsync(e => e.Id == id);
        }
    }
}