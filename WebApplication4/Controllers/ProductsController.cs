using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.Models;

namespace WebApplication4.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ShoeStoreContext _context;

        public ProductsController(ShoeStoreContext context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index(string sortOrder, string searchString, int? categoryId, int? brandId, int? colorId, int? genderId, int? materialId, int? sizeId, string season, int? productId)
        {
            // Сортування та фільтрація, як раніше
            ViewData["SortOrder"] = sortOrder;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentCategory"] = categoryId;
            ViewData["CurrentBrand"] = brandId;
            ViewData["CurrentColor"] = colorId;
            ViewData["CurrentGender"] = genderId;
            ViewData["CurrentMaterial"] = materialId;
            ViewData["CurrentSize"] = sizeId;
            ViewData["CurrentSeason"] = season ?? "";

            var categories = _context.Categories.Select(c => new { c.CategoriesId, c.Name }).ToList();
            ViewData["Categories"] = new SelectList(categories, "CategoriesId", "Name");

            var brands = _context.Brands.Select(b => new { b.BrandId, b.BrandName }).ToList();
            ViewData["Brands"] = new SelectList(brands, "BrandId", "BrandName");

            var colors = _context.Colors.Select(c => new { c.ColorId, c.ColorName }).ToList();
            ViewData["Colors"] = new SelectList(colors, "ColorId", "ColorName");

            var genders = _context.Genders.Select(g => new { g.GenderId, g.GenderName }).ToList();
            ViewData["Genders"] = new SelectList(genders, "GenderId", "GenderName");

            var materials = _context.Materials.Select(m => new { m.MaterialId, m.MaterialName }).ToList();
            ViewData["Materials"] = new SelectList(materials, "MaterialId", "MaterialName");

            var sizes = _context.Sizes.Select(s => new { s.SizeId, s.SizeValue }).ToList();
            ViewData["Sizes"] = new SelectList(sizes, "SizeId", "SizeValue");

            ViewData["Seasons"] = new SelectList(
                _context.Products
                    .Select(p => p.Season) // Беремо лише поле Season
                    .Distinct()            // Унікальні значення
                    .OrderBy(s => s)       // Сортуємо
                    .ToList(),             // Конвертуємо в список
                null                      // Значення для Value (використовується безпосередньо)
            ); ;


            var products = _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Categories)
                .Include(p => p.Material)
                .Include(p => p.Size)
                .Include(p => p.Color)
                .Include(p => p.Gender)
                .AsQueryable();

            // Фільтрація за пошуковим запитом
            if (!String.IsNullOrEmpty(searchString))
            {
                products = products.Where(p =>
                    p.Name.Contains(searchString) ||
                    p.Description.Contains(searchString) ||
                    p.Brand.BrandName.Contains(searchString) ||
                    p.Categories.Name.Contains(searchString) ||
                    p.Color.ColorName.Contains(searchString) ||
                    p.Gender.GenderName.Contains(searchString) ||
                    p.Material.MaterialName.Contains(searchString) ||
                    p.Size.SizeValue.Contains(searchString) ||
                    p.Season.Contains(searchString) ||
                    p.ProductId.ToString().Contains(searchString));  // Додано фільтрування по ID
            }

            // Фільтрація за категорією
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoriesId == categoryId);
            }

            // Фільтрація за брендом
            if (brandId.HasValue)
            {
                products = products.Where(p => p.BrandId == brandId);
            }

            // Фільтрація за кольором
            if (colorId.HasValue)
            {
                products = products.Where(p => p.ColorId == colorId);
            }

            // Фільтрація за статтю
            if (genderId.HasValue)
            {
                products = products.Where(p => p.GenderId == genderId);
            }

            // Фільтрація за матеріалом
            if (materialId.HasValue)
            {
                products = products.Where(p => p.MaterialId == materialId);
            }

            // Фільтрація за розміром
            if (sizeId.HasValue)
            {
                products = products.Where(p => p.SizeId == sizeId);
            }

            

            // Фільтрація за ID продукту
            if (productId.HasValue)
            {
                products = products.Where(p => p.ProductId == productId);
            }

            // Сортування
            switch (sortOrder)
            {
                case "id_asc":
                    products = products.OrderBy(p => p.ProductId);
                    break;
                case "id_desc":
                    products = products.OrderByDescending(p => p.ProductId);
                    break;
                case "name_asc":
                    products = products.OrderBy(p => p.Name);  // Сортування за назвою по зростанню
                    break;
                case "name_desc":
                    products = products.OrderByDescending(p => p.Name);  // Сортування за назвою по спаданні
                    break;
                case "Price":
                    products = products.OrderBy(p => p.Price);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.Price);
                    break;
                default:
                    products = products.OrderBy(p => p.Name);
                    break;
            }

            // Сортування за ID
            ViewData["IdSortParm"] = sortOrder == "id_asc" ? "id_desc" : "id_asc";

            // Сортування за назвою
            ViewData["NameSortParm"] = sortOrder == "name_asc" ? "name_desc" : "name_asc";

            // Сортування за ціною
            ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";

            return View(await products.AsNoTracking().ToListAsync());
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Products == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Categories)
                .Include(p => p.Color)
                .Include(p => p.Gender)
                .Include(p => p.Material)
                .Include(p => p.Size)
                .FirstOrDefaultAsync(m => m.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }
            
            
            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            // Вибірки для всіх полів з назвами
            ViewData["BrandId"] = new SelectList(
                _context.Brands,
                "BrandId",
                "BrandName"  // Вибірка по назві бренду
            );

            ViewData["CategoriesId"] = new SelectList(
                _context.Categories,
                "CategoriesId",
                "Name"  // Вибірка по назві категорії
            );

            ViewData["ColorId"] = new SelectList(
                _context.Colors,
                "ColorId",
                "ColorName"  // Вибірка по назві кольору
            );

            ViewData["GenderId"] = new SelectList(
                _context.Genders,
                "GenderId",
                "GenderName"  // Вибірка по назві статі
            );

            ViewData["MaterialId"] = new SelectList(
                _context.Materials,
                "MaterialId",
                "MaterialName"  // Вибірка по назві матеріалу
            );

            ViewData["SizeId"] = new SelectList(
                _context.Sizes,
                "SizeId",
                "SizeValue"  // Вибірка по назві розміру
            );

            // Вибірка для сезону(унікальні значення)
ViewData["Season"] = new SelectList(
    _context.Products
        .Select(p => p.Season) // Беремо лише поле Season
        .Distinct()            // Унікальні значення
        .OrderBy(s => s)       // Сортуємо
        .ToList(),             // Конвертуємо в список
    null                      // Значення для Value (використовується безпосередньо)
);

            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,Name,Description,Price,Quantity,Image,CategoriesId,Season,MaterialId,SizeId,ColorId,BrandId,GenderId")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "BrandId", product.BrandId);
            ViewData["CategoriesId"] = new SelectList(_context.Categories, "CategoriesId", "CategoriesId", product.CategoriesId);
            ViewData["ColorId"] = new SelectList(_context.Colors, "ColorId", "ColorId", product.ColorId);
            ViewData["GenderId"] = new SelectList(_context.Genders, "GenderId", "GenderId", product.GenderId);
            ViewData["MaterialId"] = new SelectList(_context.Materials, "MaterialId", "MaterialId", product.MaterialId);
            ViewData["SizeId"] = new SelectList(_context.Sizes, "SizeId", "SizeId", product.SizeId);
            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Products == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            // Вибірки для всіх полів, що містять назви
            ViewData["BrandId"] = new SelectList(
                _context.Brands,
                "BrandId",
                "BrandName",
                product.BrandId
            );

            ViewData["CategoriesId"] = new SelectList(
                _context.Categories,
                "CategoriesId",
                "Name",
                product.CategoriesId
            );

            ViewData["ColorId"] = new SelectList(
                _context.Colors,
                "ColorId",
                "ColorName",
                product.ColorId
            );

            ViewData["GenderId"] = new SelectList(
                _context.Genders,
                "GenderId",
                "GenderName",
                product.GenderId
            );

            ViewData["MaterialId"] = new SelectList(
                _context.Materials,
                "MaterialId",
                "MaterialName",
                product.MaterialId
            );

            ViewData["SizeId"] = new SelectList(
                _context.Sizes,
                "SizeId",
                "SizeValue",
                product.SizeId
            );

            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductId,Name,Description,Price,Quantity,Image,CategoriesId,Season,MaterialId,SizeId,ColorId,BrandId,GenderId")] Product product)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductId))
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
            ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "BrandId", product.BrandId);
            ViewData["CategoriesId"] = new SelectList(_context.Categories, "CategoriesId", "CategoriesId", product.CategoriesId);
            ViewData["ColorId"] = new SelectList(_context.Colors, "ColorId", "ColorId", product.ColorId);
            ViewData["GenderId"] = new SelectList(_context.Genders, "GenderId", "GenderId", product.GenderId);
            ViewData["MaterialId"] = new SelectList(_context.Materials, "MaterialId", "MaterialId", product.MaterialId);
            ViewData["SizeId"] = new SelectList(_context.Sizes, "SizeId", "SizeId", product.SizeId);
            return View(product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Products == null)
            {
                return NotFound();
            }

            // Завантажуємо продукт і включаємо зв'язки з іншими таблицями, щоб вивести назви
            var product = await _context.Products
                .Include(p => p.Brand)    // Завантажуємо бренд
                .Include(p => p.Categories)    // Завантажуємо категорію
                .Include(p => p.Color)    // Завантажуємо колір
                .Include(p => p.Gender)    // Завантажуємо стать
                .Include(p => p.Material)    // Завантажуємо матеріал
                .Include(p => p.Size)    // Завантажуємо розмір
                .FirstOrDefaultAsync(m => m.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            // Повертаємо продукт з додатковою інформацією (назви брендів, категорій і т.д.)
            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Products == null)
            {
                return Problem("Entity set 'ShoeStoreContext.Products'  is null.");
            }
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
          return (_context.Products?.Any(e => e.ProductId == id)).GetValueOrDefault();
        }
    }
}
