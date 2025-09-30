using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Models;
using System.Linq;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Authorization;
namespace MyApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly AplicatieContext _context;

        public ProductController(AplicatieContext context)
        {
            _context = context;
        }

        
        // GET: Product
        [Authorize]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Products.ToListAsync());
        }

        // GET: Product/Create
        public IActionResult Create()
        {   
            return View(new Product());
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                if (product.IsActive)
                {
                    // Dezactivează toate produsele active anterior
                    var activeProducts = _context.Products.Where(p => p.IsActive == true);
                    foreach (var p in activeProducts)
                    {
                        p.IsActive = false;
                    }
                }else{
                    product.IsActive = false;
                }

                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        [HttpGet]
    public IActionResult Edit(int id)
    {
        var product = _context.Products.Find(id);
        if (product == null)
            return NotFound();

        Console.WriteLine(id);


        return View(product);
    }

        [HttpPost]
    public IActionResult Edit(Product model)

    {
        if (!ModelState.IsValid)
            return View(model);

        var existing = _context.Products.Find(model.Id);
        if (existing == null)
            return NotFound();

        if (!string.IsNullOrEmpty(model.InternLowPrice))
                existing.InternLowPrice = model.InternLowPrice;

            if (!string.IsNullOrEmpty(model.InternHighPrice))
                existing.InternHighPrice = model.InternHighPrice;

            if (!string.IsNullOrEmpty(model.Description))
                existing.Description = model.Description;


            if (model.IsActive)
                {
                    existing.IsActive = model.IsActive;
                    DeactivateOtherProducts();
                }

            Console.WriteLine(existing.IsActive);
            
            if (!string.IsNullOrEmpty(model.ExternLowPrice))
                existing.ExternLowPrice = model.ExternLowPrice;
            
            if (!string.IsNullOrEmpty(model.ExternHighPrice))
                existing.ExternHighPrice = model.ExternHighPrice;

            if (!string.IsNullOrEmpty(model.MailAddress))
                existing.MailAddress = model.MailAddress;

            if (!string.IsNullOrEmpty(model.TelephoneNumber))
                existing.TelephoneNumber = model.TelephoneNumber;

            if (!string.IsNullOrEmpty(model.TextFirst))
                existing.TextFirst = model.TextFirst;

            if (!string.IsNullOrEmpty(model.TextSecond))
                existing.TextSecond = model.TextSecond;

            if (!string.IsNullOrEmpty(model.TextThird))
                existing.TextThird = model.TextThird;


        
        Console.WriteLine("Produs: {model.IsActive}");
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    private void DeactivateOtherProducts()
            {
                var activeProducts = _context.Products.Where(p => p.IsActive == true).ToList();
                foreach (var p in activeProducts)
                {
                    p.IsActive = false;
                }
                _context.SaveChanges();
            }


    }
}