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
    public class OrdersController : Controller
    {
        private readonly ShoeStoreContext _context;

        public OrdersController(ShoeStoreContext context)
        {
            _context = context;
        }

        // GET: Orders
        public async Task<IActionResult> Index(string searchString, string orderDateSort, string statusSort, string totalAmountSort, string userSort)
        {

           
            orderDateSort = orderDateSort ?? "default";
            totalAmountSort = totalAmountSort ?? "default";
            userSort = userSort ?? "default";

            
            ViewData["CurrentFilter"] = searchString;
            ViewData["OrderDateSort"] = orderDateSort;
            ViewData["TotalAmountSort"] = totalAmountSort;
            ViewData["UserSort"] = userSort;

            
            var orders = _context.Orders
                .Include(o => o.User)
                .Include(o => o.ShippingMethods)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                orders = orders.Where(o =>
                    o.Status.Contains(searchString) || 
                    o.User.LastName.Contains(searchString) || 
                    o.User.FirstName.Contains(searchString) || 
                    (o.User.LastName + " " + o.User.FirstName).Contains(searchString) || 
                    o.TotalAmount.ToString().Contains(searchString) || 
                    o.OrderDate.ToString().Contains(searchString) || 
                    o.ShippingMethods.MethodName.Contains(searchString) 
                );
            }

            
            if (orderDateSort != "default")
            {
                orders = orderDateSort == "orderDate_desc"
                    ? orders.OrderByDescending(o => o.OrderDate)
                    : orders.OrderBy(o => o.OrderDate);
            }

            
            if (totalAmountSort != "default")
            {
                orders = totalAmountSort == "totalAmount_desc"
                    ? orders.OrderByDescending(o => o.TotalAmount)
                    : orders.OrderBy(o => o.TotalAmount);
            }

            
            if (userSort != "default")
            {
                orders = userSort == "user_desc"
                    ? orders.OrderByDescending(o => o.User.LastName)
                    : orders.OrderBy(o => o.User.LastName);
            }

            
            var orderList = await orders.AsNoTracking().ToListAsync();

            
            ViewData["AverageOrderValue"] = orderList.Any()
                ? Math.Round(orderList.Average(o => o.TotalAmount), 2)
                : 0;


            return View(orderList);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.ShippingMethods)
                .Include(o => o.User)
                .FirstOrDefaultAsync(m => m.OrdersId == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
           
          ViewData["ShippingMethodsId"] = new SelectList(
        _context.ShippingMethods,
        "ShippingMethodsId",
        "MethodName" 
    );

            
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

        // POST: Orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrdersId,OrderDate,Status,TotalAmount,UserId,ShippingMethodsId")] Order order)
        {
            if (ModelState.IsValid)
            {
                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ShippingMethodsId"] = new SelectList(_context.ShippingMethods, "ShippingMethodsId", "ShippingMethodsId", order.ShippingMethodsId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", order.UserId);
            return View(order);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            
            var users = _context.Users
                .Select(user => new
                {
                    user.UserId,
                    FullName = user.FirstName + " " + user.LastName
                })
                .ToList();

            ViewData["UserId"] = new SelectList(
                users,                 
                "UserId",              
                "FullName",            
                order.UserId           
            );

            
            ViewData["ShippingMethodsId"] = new SelectList(
                _context.ShippingMethods,  
                "ShippingMethodsId",       
                "MethodName",              
                order.ShippingMethodsId    
            );
            return View(order);
        }

        // POST: Orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrdersId,OrderDate,Status,TotalAmount,UserId,ShippingMethodsId")] Order order)
        {
            if (id != order.OrdersId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.OrdersId))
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
            ViewData["ShippingMethodsId"] = new SelectList(_context.ShippingMethods, "ShippingMethodsId", "ShippingMethodsId", order.ShippingMethodsId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", order.UserId);
            return View(order);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.ShippingMethods)
                .Include(o => o.User)
                .FirstOrDefaultAsync(m => m.OrdersId == id);
            if (order == null)
            {
                return NotFound();
            }



            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Orders == null)
            {
                return Problem("Entity set 'ShoeStoreContext.Orders'  is null.");
            }
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(int id)
        {
          return (_context.Orders?.Any(e => e.OrdersId == id)).GetValueOrDefault();
        }
    }
}
