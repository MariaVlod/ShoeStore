using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;

namespace WebApplication4.Controllers
{
    public class StatisticsController : Controller
    {
        private readonly ShoeStoreContext _context;
        public StatisticsController(ShoeStoreContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {







            
                    var mostPopularProduct = await _context.Products
            .Select(p => new
            {
                Product = p.Name,
                OrdersCount = p.OrderDetails.Count()
            })
            .OrderByDescending(p => p.OrdersCount)
            .FirstOrDefaultAsync();

                    var mostActiveUser = await _context.Users
            .Select(u => new
            {
                User = $"{u.FirstName} {u.LastName}",
                OrdersCount = u.Orders.Count()
            })
            .OrderByDescending(u => u.OrdersCount)
            .FirstOrDefaultAsync();

            
            var mostExpensiveProduct = await _context.Products
                .OrderByDescending(p => p.Price)
                .Select(p => new { p.Name, p.Price })
                .FirstOrDefaultAsync();
            ViewData["MostExpensiveProduct"] = mostExpensiveProduct;

            
            var cheapestProduct = await _context.Products
                .OrderBy(p => p.Price)
                .Select(p => new { p.Name, p.Price })
                .FirstOrDefaultAsync();
            ViewData["CheapestProduct"] = cheapestProduct;

            
            var leastPopularProduct = await _context.Products
                .Select(p => new
                {
                    Product = p.Name,
                    OrdersCount = p.OrderDetails.Count()
                })
                .OrderBy(p => p.OrdersCount)
                .FirstOrDefaultAsync();


            
            var totalRevenue = Math.Round((await _context.OrderDetails
                .SumAsync(od => (decimal?)(od.Quantity * od.Product.Price)) ?? 0), 2);

            
            var averageProductPrice = Math.Round(await _context.Products
                .AverageAsync(p => p.Price), 2);

            
            var lastMonthOrders = await _context.Orders
                .Where(o => o.OrderDate >= DateTime.Now.AddMonths(-1))
                .CountAsync();

            
            var mostPopularBrand = await _context.Brands
                .Select(b => new
                {
                    Brand = b.BrandName,
                    OrdersCount = b.Products
                        .SelectMany(p => p.OrderDetails)
                        .Count()
                })
                .OrderByDescending(b => b.OrdersCount)
                .FirstOrDefaultAsync();

            
            var mostPopularColor = await _context.Colors
                .Select(c => new
                {
                    Color = c.ColorName,
                    OrdersCount = c.Products
                        .SelectMany(p => p.OrderDetails)
                        .Count()
                })
                .OrderByDescending(c => c.OrdersCount)
                .FirstOrDefaultAsync();


            
            var mostPopularMaterial = await _context.Materials
                .Select(m => new
                {
                    Material = m.MaterialName,
                    OrdersCount = m.Products
                        .SelectMany(p => p.OrderDetails)
                        .Count()
                })
                .OrderByDescending(m => m.OrdersCount)
                .FirstOrDefaultAsync();

            
            var mostPopularSize = await _context.Sizes
                .Select(s => new
                {
                    Size = s.SizeValue,
                    OrdersCount = s.Products
                        .SelectMany(p => p.OrderDetails)
                        .Count()
                })
                .OrderByDescending(s => s.OrdersCount)
                .FirstOrDefaultAsync();

            
            var mostPopularCategory = await _context.Categories
                .Select(c => new
                {
                    Category = c.Name,
                    OrdersCount = c.Products
                        .SelectMany(p => p.OrderDetails)
                        .Count()
                })
                .OrderByDescending(c => c.OrdersCount)
                .FirstOrDefaultAsync();


           
            var mostPopularSeason = await _context.Products
                .GroupBy(p => p.Season)
                .Select(g => new
                {
                    Season = g.Key,
                    OrdersCount = g.SelectMany(p => p.OrderDetails).Count()
                })
                .OrderByDescending(g => g.OrdersCount)
                .FirstOrDefaultAsync();

           
            var largestOrder = await _context.Orders
                .OrderByDescending(o => o.TotalAmount)
                .Select(o => new { o.OrdersId, o.TotalAmount })
                .FirstOrDefaultAsync();

            
            var smallestOrder = await _context.Orders
                .OrderBy(o => o.TotalAmount)
                .Select(o => new { o.OrdersId, o.TotalAmount })
                .FirstOrDefaultAsync();

        
            var cancelledOrdersCount = await _context.Orders
                .CountAsync(o => o.Status == "Скасовано");

            
            var usersWithReviewsPercentage = Math.Round(
                (double)await _context.Reviews
                    .Select(r => r.UserId)
                    .Distinct()
                    .CountAsync() / await _context.Users.CountAsync() * 100,
                2
            );

            
            var averageDeliveryTime = await _context.Orders
                .Where(o => o.Status == "Доставлено")
                .AverageAsync(o => (double?)o.ShippingMethods.DeliveryTime);

            
            averageDeliveryTime = averageDeliveryTime.HasValue
                ? Math.Round(averageDeliveryTime.Value)
                : (double?)null;



            
            var averageRating = await _context.Reviews
                .AverageAsync(r => (double?)r.Rating) ?? 0;

            
            var highestRatedProducts = await _context.Reviews
                .GroupBy(r => r.ProductId)
                .Select(g => new
                {
                    ProductName = g.First().Product.Name,
                    AverageRating = g.Average(r => r.Rating)
                })
                .Where(p => p.AverageRating == 5) 
                .ToListAsync();

            
            var topRatedProducts = highestRatedProducts
                .Select(p => $"{p.ProductName} ({Math.Round(p.AverageRating, 2)})")
                .ToList();

            ViewData["HighestRatedProducts"] = topRatedProducts.Any()
                ? string.Join(", ", topRatedProducts)
                : "Немає даних";




            
            var lowestRatedProduct = await _context.Reviews
                .GroupBy(r => r.ProductId)
                .Select(g => new
                {
                    ProductName = g.First().Product.Name,
                    AverageRating = g.Average(r => r.Rating)
                })
                .OrderBy(g => g.AverageRating)
                .FirstOrDefaultAsync();

            ViewData["MostPopularProduct"] = mostPopularProduct != null
             ? $"{mostPopularProduct.Product} - {mostPopularProduct.OrdersCount} замовлень"
                : "Немає даних";


            ViewData["MostActiveUser"] = mostActiveUser != null
            ? $"{mostActiveUser.User} - {mostActiveUser.OrdersCount} замовлень"
            : "Немає даних";

            ViewData["LeastPopularProduct"] = leastPopularProduct?.Product ?? "Немає даних";
            ViewData["TotalRevenue"] = totalRevenue;
            ViewData["AverageProductPrice"] = averageProductPrice;
            ViewData["LastMonthOrders"] = lastMonthOrders;


            ViewData["MostPopularBrand"] = mostPopularBrand != null
            ? $"{mostPopularBrand.Brand} - {mostPopularBrand.OrdersCount} замовлень"
            : "Немає даних";

            ViewData["MostPopularColor"] = mostPopularColor != null
            ? $"{mostPopularColor.Color} - {mostPopularColor.OrdersCount} замовлень"
            : "Немає даних";

            ViewData["MostPopularMaterial"] = mostPopularMaterial != null
                ? $"{mostPopularMaterial.Material} - {mostPopularMaterial.OrdersCount} замовлень"
                : "Немає даних";

            ViewData["MostPopularSize"] = mostPopularSize != null
                ? $"{mostPopularSize.Size} - {mostPopularSize.OrdersCount} замовлень"
                : "Немає даних";

            ViewData["MostPopularCategory"] = mostPopularCategory != null
                ? $"{mostPopularCategory.Category} - {mostPopularCategory.OrdersCount} замовлень"
                : "Немає даних";

            ViewData["MostPopularSeason"] = mostPopularSeason != null
                ? $"{mostPopularSeason.Season} - {mostPopularSeason.OrdersCount} замовлень"
                : "Немає даних";

            ViewData["LargestOrder"] = largestOrder != null
             ? $"{largestOrder.TotalAmount:F2} грн (ID: {largestOrder.OrdersId})"
             : "Немає даних";

            ViewData["SmallestOrder"] = smallestOrder != null
                ? $"{smallestOrder.TotalAmount:F2} грн (ID: {smallestOrder.OrdersId})"
                : "Немає даних";

            ViewData["CancelledOrdersCount"] = cancelledOrdersCount;
            ViewData["UsersWithReviewsPercentage"] = usersWithReviewsPercentage;
            ViewData["AverageDeliveryTime"] = averageDeliveryTime.HasValue
              ? $"{averageDeliveryTime.Value} днів"
                : "Немає даних";



            ViewData["AverageRating"] = averageRating.ToString("F2");
            ViewData["HighestRatedProducts"] = topRatedProducts.Any()
                ? string.Join(", ", topRatedProducts)
                : "Немає даних";
            ViewData["LowestRatedProduct"] = lowestRatedProduct?.ProductName ?? "Немає даних";
            ViewData["LowestRating"] = lowestRatedProduct?.AverageRating.ToString("F2") ?? "Немає даних";

            return View();
        }
    }
}
