using ClothingMVC.Areas.AdminPanel.ViewModel;
using ClothingMVC.Data;
using ClothingMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClothingMVC.Areas.AdminPanel.Controllers
{
    [Authorize(Roles ="Admin,SuperAdmin")]
    [Area("AdminPanel")]
    public class ClothingController : Controller
    {
        private ClothingDbContext _context { get; }
        public ClothingController(ClothingDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Clothings.Where(c => !c.IsDeleted));
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductVM vm)
        {
            if (!ModelState.IsValid)return View(vm);
            Clothing clothing = new Clothing()
            {
                Title=vm.title,
                Price=vm.price,
                Description=vm.description,

            };
            if (vm.imageFile!=null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.imageFile.FileName);
                string pathName = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot","assets","images",fileName);
                using (FileStream stream=new FileStream(pathName,FileMode.Create))
                {
                    await vm.imageFile.CopyToAsync(stream);
                }
                clothing.ImageUrel = fileName;
            }
            await _context.AddAsync(clothing);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();
            Clothing varOlan = _context.Clothings.Where(c => !c.IsDeleted).FirstOrDefault(c=>c.Id==id);
            if (varOlan == null)return NotFound();
            varOlan.IsDeleted= true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public IActionResult Update(int? id)
        {
            if (id == null) return BadRequest();
            Clothing varOlan = _context.Clothings.Where(c => !c.IsDeleted).FirstOrDefault(c => c.Id == id);
            if (varOlan == null) return NotFound();
            ProductVM vm = new ProductVM()
            {
                title=varOlan.Title,
                description=varOlan.Description,
                price=varOlan.Price,
            };
            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int? id,ProductVM vm)
        {
            if (id == null) return BadRequest();
            Clothing varOlan = _context.Clothings.Where(c => !c.IsDeleted).FirstOrDefault(c => c.Id == id);
            if (varOlan == null) return NotFound();
            varOlan.Title = vm.title;
            varOlan.Price = vm.price;
            varOlan.Description = vm.description;
            if (vm.imageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.imageFile.FileName);
                string pathName = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", "images", fileName);
                using (FileStream stream = new FileStream(pathName, FileMode.Create))
                {
                    await vm.imageFile.CopyToAsync(stream);
                }
                varOlan.ImageUrel = fileName;
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
