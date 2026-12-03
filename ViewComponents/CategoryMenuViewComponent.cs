using FoodHub.Data;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.ViewComponents;

public class CategoryMenuViewComponent : ViewComponent
{
    private readonly AppDbContext _db;

    public CategoryMenuViewComponent(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var items = await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryMenuItem(c.Name, c.Slug, c.Icon, c.Restaurants.Count))  
            .ToListAsync();

        return View(items);   
    }
}
