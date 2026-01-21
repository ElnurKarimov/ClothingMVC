using ClothingMVC.Data;
using Microsoft.AspNetCore.Mvc;

namespace ClothingMVC.Controllers
{
    public class HomeController : Controller
    {
        private ClothingDbContext _context { get; }
        public HomeController(ClothingDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Clothings.Where(c=>!c.IsDeleted));
        }
    }
}
