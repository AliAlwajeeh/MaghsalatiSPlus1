// في: Controllers/OrdersController.cs

using MaghsalatiSPlusApp.Data;
using MaghsalatiSPlusApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MaghsalatiSPlusApp.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        // --- عرض كل الطلبات ---
        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders.Include(o => o.Customer).ToListAsync();
            return View(orders);
        }

        // --- عرض تفاصيل طلب واحد (مع أصنافه) ---
        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            // استخدم Include لجلب الأصناف مع الطلب
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Category) // (اختياري) جلب القسم مع الصنف
                .FirstOrDefaultAsync(m => m.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }

        // --- عرض صفحة إنشاء طلب جديد ---
        // GET: Orders/Create
        // في: Controllers/OrdersController.cs

        [HttpGet]
        public IActionResult Create()
        {
            var model = new CreateOrderViewModel();
            model.OrderItems.Add(new CreateOrderItemViewModel());

            // --- هذا الجزء ضروري جدًا ---
            // تجهيز القوائم المنسدلة للواجهة
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Name");
            // (لاحقاً سنحتاج لهذا أيضاً في العرض الجزئي)
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");

            return View(model);
        }
        // --- معالجة طلب إنشاء الطلب (الأكثر أهمية) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateOrderViewModel model)
        {
            // إزالة الأصناف الفارغة التي قد يضيفها المستخدم بالخطأ
            model.OrderItems.RemoveAll(i => string.IsNullOrWhiteSpace(i.ItemName));

            if (!model.OrderItems.Any())
            {
                ModelState.AddModelError("", "يجب إضافة صنف واحد على الأقل.");
            }

            if (ModelState.IsValid)
            {
                // 1. إنشاء كائن الطلب الرئيسي
                var newOrder = new Order
                {
                    OrderDate = System.DateTime.UtcNow,
                    CustomerId = model.CustomerId,
                    // سنحسب الإجمالي ونضعه لاحقًا
                };

                // 2. المرور على كل صنف في النموذج، وتحويله إلى OrderItem، ومعالجة الصورة
                foreach (var itemViewModel in model.OrderItems)
                {
                    var newOrderItem = new OrderItem
                    {
                        ItemName = itemViewModel.ItemName,
                        Quantity = itemViewModel.Quantity,
                        Service = itemViewModel.Service,
                        Price = itemViewModel.Price,
                        CategoryId = itemViewModel.CategoryId
                    };

                    // معالجة الصورة المرفوعة
                    if (itemViewModel.ImageFile != null && itemViewModel.ImageFile.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await itemViewModel.ImageFile.CopyToAsync(memoryStream);
                            newOrderItem.ImageData = memoryStream.ToArray();
                        }
                    }
                    newOrder.OrderItems.Add(newOrderItem);
                }

                // 3. حساب الإجمالي النهائي الآن بعد إضافة كل الأصناف
                newOrder.TotalAmount = newOrder.OrderItems.Sum(oi => oi.Price * oi.Quantity);

                // 4. عملية حفظ واحدة ومباشرة
                _context.Orders.Add(newOrder);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // في حالة فشل التحقق، أعد تعبئة القوائم المنسدلة
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Name", model.CustomerId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return View(model);
        }

        // --- دوال التعديل والحذف (مبسطة) ---
        // (يمكنك بناؤها بنفس طريقة Create مع جلب الكائن أولاً)
    }
}