using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.Models;

namespace WebApplication4.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly ShoeStoreContext _context;

        public ReviewsController(ShoeStoreContext context)
        {
            _context = context;
        }

        // GET: Reviews
        public async Task<IActionResult> Index(string sortOrder, string searchString, int? productId, int? userId)
        {

            // Сортування та фільтрація
            ViewData["SortOrder"] = sortOrder;
            ViewData["RatingSortParm"] = String.IsNullOrEmpty(sortOrder) ? "rating_desc" : "Rating";
            ViewData["FamilyNameSortParm"] = sortOrder == "FamilyName" ? "familyName_desc" : "FamilyName";
            ViewData["ProductNameSortParm"] = sortOrder == "ProductName" ? "productName_desc" : "ProductName";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentProduct"] = productId;
            ViewData["CurrentUser"] = userId;

            var products = _context.Products.Select(p => new { p.ProductId, p.Name }).ToList();
            ViewData["Products"] = new SelectList(products, "ProductId", "Name");

            var users = _context.Users
    .OrderBy(u => u.LastName)    // Сортування за прізвищем
    .ThenBy(u => u.FirstName)    // Додаткове сортування за ім'ям
    .Select(u => new
    {
        u.UserId,
        FullName = u.FirstName + " " + u.LastName // Ім'я + Прізвище
    })
    .ToList();

            ViewData["Users"] = new SelectList(users, "UserId", "FullName");

            var reviews = _context.Reviews
                .Include(r => r.Product)
                .Include(r => r.User)
                .AsQueryable();

            // Фільтрація за пошуковим запитом
            if (!String.IsNullOrEmpty(searchString))
            {
                reviews = reviews.Where(r =>
                    r.Comment.Contains(searchString) ||
                    r.Product.Name.Contains(searchString) ||
                    r.User.LastName.Contains(searchString) ||
                    r.Rating.ToString().Contains(searchString));
            }

            // Фільтрація за продуктом
            if (productId.HasValue)
            {
                reviews = reviews.Where(r => r.ProductId == productId);
            }

            // Фільтрація за користувачем
            if (userId.HasValue)
            {
                reviews = reviews.Where(r => r.UserId == userId);
            }

            // Сортування
            switch (sortOrder)
            {
                case "rating_desc":
                    reviews = reviews.OrderByDescending(r => r.Rating);
                    break;
                case "Rating":
                    reviews = reviews.OrderBy(r => r.Rating);
                    break;
                case "familyName_desc":
                    reviews = reviews.OrderByDescending(r => r.User.LastName);
                    break;
                case "FamilyName":
                    reviews = reviews.OrderBy(r => r.User.LastName);
                    break;
                case "productName_desc":
                    reviews = reviews.OrderByDescending(r => r.Product.Name);
                    break;
                case "ProductName":
                    reviews = reviews.OrderBy(r => r.Product.Name);
                    break;
                case "date_desc":
                    reviews = reviews.OrderBy(r => r.ReviewDate);
                    break;
                case "Date":
                    reviews = reviews.OrderByDescending(r => r.ReviewDate);
                    break;
                default:
                    reviews = reviews.OrderBy(r => r.Rating);
                    break;
            }

            return View(await reviews.AsNoTracking().ToListAsync());
        }

        // GET: Reviews/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Reviews == null)
            {
                return NotFound();
            }

            var review = await _context.Reviews
                .Include(r => r.Product)
                .Include(r => r.User)
                .FirstOrDefaultAsync(m => m.ReviewsId == id);
            if (review == null)
            {
                return NotFound();
            }

            return View(review);
        }

        // GET: Reviews/Create
        public IActionResult Create()
        {// Для списку товарів відображати назву товару замість ProductId
         // Для списку товарів відображати назву товару замість ProductId
            ViewData["ProductId"] = new SelectList(_context.Products, "ProductId", "Name"); // Назва товару

            // Для списку користувачів відображати Ім'я та Прізвище
            ViewData["UserId"] = new SelectList(
                _context.Users.Select(u => new
                {
                    u.UserId,
                    FullName = u.FirstName + " " + u.LastName
                }),
                "UserId",
                "FullName"
            );
            return View();
        }

        // POST: Reviews/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReviewsId,Rating,Comment,ReviewDate,UserId,ProductId")] Review review)
        {
            if (ModelState.IsValid)
            {
                _context.Add(review);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "ProductId", "ProductId", review.ProductId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", review.UserId);
            return View(review);
        }

        // GET: Reviews/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Reviews == null)
            {
                return NotFound();
            }

            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return NotFound();
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "ProductId", "ProductId", review.ProductId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", review.UserId);
            return View(review);
        }

        // POST: Reviews/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReviewsId,Rating,Comment,ReviewDate,UserId,ProductId")] Review review)
        {
            if (id != review.ReviewsId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(review);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReviewExists(review.ReviewsId))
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
            ViewData["ProductId"] = new SelectList(_context.Products, "ProductId", "ProductId", review.ProductId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", review.UserId);
            return View(review);
        }

        // GET: Reviews/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Reviews == null)
            {
                return NotFound();
            }

            var review = await _context.Reviews
                .Include(r => r.Product)
                .Include(r => r.User)
                .FirstOrDefaultAsync(m => m.ReviewsId == id);
            if (review == null)
            {
                return NotFound();
            }

            return View(review);
        }

        // POST: Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Reviews == null)
            {
                return Problem("Entity set 'ShoeStoreContext.Reviews'  is null.");
            }
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                _context.Reviews.Remove(review);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReviewExists(int id)
        {
          return (_context.Reviews?.Any(e => e.ReviewsId == id)).GetValueOrDefault();
        }
    }
}
