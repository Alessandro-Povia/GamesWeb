using GamesWeb.Data;
using GamesWeb.Models;
using GamesWeb.Models.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;

namespace GamesWeb.Controllers
{
    public class ProductController : Controller
    {
        public readonly ApplicationDbContext _db;
        public readonly IWebHostEnvironment _webHostEnvironment;
        public ProductController(ApplicationDbContext db, IWebHostEnvironment webHostEnvironment)
        {
            _db = db;
            _webHostEnvironment = webHostEnvironment;;
        }

        public IActionResult Index()
        {
            List<Product> lijstProducten = _db.Products.ToList();
            return View(lijstProducten);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Create(ProductVM obj, IFormFile? file)
        {


            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                if (file != null)
                {   
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string productPath = Path.Combine(wwwRootPath, @"images\product");

                    using (var fileStream = new FileStream(Path.Combine(productPath, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }

                    obj.Product.ImageUrl = @"\images\product\" + fileName;
                }

                _db.Products.Add(obj.Product);
                //enkel na volgende lijn ga je effectief wegschrijven naar de database.
                //zo kan je bijvoorbeeld meerdere wijzingen bijhouden / klaarzetten en dan maar
                //1 keer naar de database gaan wanneer je klaar bent met alles
                _db.SaveChanges();
                //bericht toevoegen aan TempData om op volgende pagina melding te tonen
                TempData["success"] = "Product created successfully";
                //Je wilt een actie van de controller met de naam Index terug uitvoeren
                //hiermee worden alle categories terug geladen en getoond en ga je terug naar deze pagina
                return RedirectToAction("Index", "Product");
            }
            return View(obj);


        }
        
        public IActionResult Create(int? id)
        {
            IEnumerable<SelectListItem> categoryList = _db.Categories.Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            });

            ProductVM productVM = new ProductVM();
            productVM.Product = new Product();
            productVM.CategoryList = categoryList;
            return View(productVM);

            if (id == null || id == 0)
            {
                return View(productVM);
            }
            else
            {
                productVM.Product = _db.Products.FirstOrDefault(u => u.Id == id);
                return View(productVM);

            }


        }

        public IActionResult Delete(int? Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }
            Product productFromDb = _db.Products.Find(Id);
            if (productFromDb == null)
            {
                return NotFound();
            }
            return View(productFromDb);
        }

        [HttpPost, ActionName("Delete")]

        public IActionResult DeletePost(int? Id)
        {
            Product productFromDb = _db.Products.Find(Id);

            if (productFromDb == null)
            {
                return NotFound();
            }



            _db.Products.Remove(productFromDb);
            _db.SaveChanges();


            return RedirectToAction("Index", "Product");
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            Product productFromDb = _db.Products.Find(id);
            if (productFromDb == null)
            {
                return NotFound();
            }

            // Bouw de ProductVM netjes op, inclusief de categorielijst!
            ProductVM productVM = new ProductVM
            {
                Product = productFromDb,
                CategoryList = _db.Categories.Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                })
            };

            // We sturen nu de ProductVM naar de View, matcht perfect!
            return View(productVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProductVM obj, IFormFile? file)
        {
            // Zorg dat .NET niet struikelt over de dropdown validatie bij het submitten
            ModelState.Remove("CategoryList");

            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string productPath = Path.Combine(wwwRootPath, @"images\product");

                    // Als er al een oude afbeelding was, verwijder die optioneel eerst om rommel te voorkomen
                    if (!string.IsNullOrEmpty(obj.Product.ImageUrl))
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Product.ImageUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var fileStream = new FileStream(Path.Combine(productPath, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }

                    obj.Product.ImageUrl = @"\images\product\" + fileName;
                }

                _db.Products.Update(obj.Product);
                _db.SaveChanges();
                TempData["success"] = "Product updated successfully";
                return RedirectToAction("Index", "Product");
            }

            // Als validatie faalt, vul de lijst opnieuw zodat de dropdown niet crashed
            obj.CategoryList = _db.Categories.Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            });
            return View(obj);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            // Zoek het product op basis van het meegegeven ID
            Product product = _db.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            // Stuur het losse product naar de Details View
            return View(product);
        }
    }

}
