using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Winter__MVC.Areas.AdminPanel.ViewModel;
using Winter__MVC.Data;
using Winter__MVC.Models;

namespace Winter__MVC.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class CategoryController : Controller
    {
        private WinterDbContext _context { get; }
        public CategoryController(WinterDbContext context)
        {
            _context=context;
        }
        public IActionResult Index()
        {
            //List<Category> categories = _context.categories.Where(c => !c.IsDeleted).ToList();
            //CategoryVM categoryVM = new CategoryVM{
            //    Categories=categories 
            //};
            return View(_context.categories.Where(c => !c.IsDeleted));
        }

        //Create pagesinin GETidir(yeni ancaq view u gosterir)
        public IActionResult Create()
        {
            return View();
        }
        //Category tablenin Postudur(Create CRUD-C)
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Create(CategoryVM categoryVM)
        {
            if (!ModelState.IsValid) {
                return View(categoryVM);
            }
            Category category = new Category
            {
                Name=categoryVM.Name
            };
            await _context.categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
