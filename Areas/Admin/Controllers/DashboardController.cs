using FoodHub.Areas.Admin.Data;
using FoodHub.Areas.Admin.Models;
using FoodHub.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Areas.Admin.Controllers;


[Area("Admin")]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    // GET /Admin/Dashboard
    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            
            Restaurants = await _db.Restaurants.CountAsync(),
            OpenNow = await _db.Restaurants.CountAsync(r => r.IsOpen),
            MenuItems = await _db.MenuItems.CountAsync(),
            Reviews = await _db.Reviews.CountAsync(),

           
            RevenueToday = FakeDashboardData.RevenueToday,
            OrdersToday = FakeDashboardData.OrdersToday,
            Week = FakeDashboardData.Week(),
            RecentOrders = FakeDashboardData.RecentOrders()
        };

        return View(vm);
    }
}
