using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Winter__MVC.Data;
using Winter__MVC.Models;
using Winter__MVC.ViewModel;

namespace Winter__MVC.Controllers
{
    public class HomeController : Controller
    {
        private WinterDbContext _context { get; }
        public HomeController(WinterDbContext context)
        {
            _context=context;
        }
        public IActionResult Index()
        {
            Summary summary = _context.summary.FirstOrDefault();
            List<Category> categories = _context.categories.Where(c => !c.IsDeleted).ToList();
            List<Product> products = _context.products.Where(c => !c.IsDeleted)
                .Include(p => p.category).Include(e => e.productImages).ToList();
            WinterViewModel winter = new WinterViewModel
            {
                Products=products,
                Categories=categories,
                Summary=summary
            };
            return View(winter);
        }
    }
}
