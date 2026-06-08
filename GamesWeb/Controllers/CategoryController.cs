using GamesWeb.Data;
using GamesWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GamesWeb.Controllers
{
    public class CategoryController: Controller
    {
        public readonly ApplicationDbContext _db;

        public CategoryController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            List<Category> objListCat = _db.Categories.ToList();
            return View(objListCat);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]


        public IActionResult Create(Category obj)
        {
            if (obj.Name == obj.DisplayOrder.ToString())
            {
                ModelState.AddModelError("Name", "Display Order cannot exactly match the name.");
            }
            if (obj.Name != null && obj.Name.ToLower() == "test")
            {
                ModelState.AddModelError("", "Name test is not allowed.");
            }
            if (ModelState.IsValid)
            {
                _db.Categories.Add(obj);
                _db.SaveChanges();

                TempData["gelukt"] = "Category added succesfully.";
                return RedirectToAction("Index", "Category");

            }
            return View();
        }

        
        public IActionResult Delete(int? Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }
            Category categoryFromDb = _db.Categories.Find(Id);
            if (categoryFromDb == null)
            {
                return NotFound();
            }
            return View(categoryFromDb);
        }

        [HttpPost, ActionName("Delete")]

        public IActionResult DeletePost(int? Id)
        {
            Category categoryFromDb = _db.Categories.Find(Id);

            if (categoryFromDb == null)
            {
                return NotFound();
            }



            _db.Categories.Remove(categoryFromDb);
            _db.SaveChanges();


            return RedirectToAction("Index", "Category");
        }

        public IActionResult Edit(int? id)
        {
            //Controle op ID
            if (id == null || id == 0)
            {
                return NotFound();
            }

            //Dit gebruiken als ID != pk
            //Category? categoryfromDb1 = _db.Categories.FirstOrDefault(u => u.Id == id);

            //Op basis van ID het juiste Category object uit _db ophalen
            //Dit werkt alleen maar als ID pk is (in dit geval kan dat => ID = pk)
            Category categoryFromDb = _db.Categories.Find(id);
            if (categoryFromDb == null)
            {
                return NotFound();
            }
            return View(categoryFromDb);
        }

        [HttpPost]
        public IActionResult Edit(Category obj)
        {
            if (ModelState.IsValid)
            {
                _db.Categories.Update(obj);
                _db.SaveChanges();
                //Je wil een actie van de controller met de naam Index terug uitvoeren
                //Hiermee worden alle categories terug geladen en getoond en ge je terug naar deze pagina
                return RedirectToAction("Index", "Category");
            }
            return View();
        }
    }
}
