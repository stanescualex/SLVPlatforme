using Microsoft.AspNetCore.Mvc;
using MyApp.Data;
using MyApp.Models;
using System;
using System.Linq;

namespace MyApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsApiController : ControllerBase
    {
        private readonly AplicatieContext _context;

        public ProductsApiController(AplicatieContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(_context.Products.ToList());
        }

        [HttpGet("active")]
        public IActionResult GetActiveProduct()
        {
            var activeProduct = _context.Products.FirstOrDefault(p => p.IsActive == true);
            return Ok(activeProduct);
        }

        [HttpPost]
        public IActionResult PostProduct([FromBody] Product product)
        {
            if(product.IsActive){
                DeactivateOtherProducts();
            }
            _context.Products.Add(product);
            _context.SaveChanges();
            return Ok(product);
        }

        [HttpPut("{id}")]
        public IActionResult PutProduct(int id, [FromBody] Product product)
        {
            if( product.IsActive){
                DeactivateOtherProducts();
            }
            var existing = _context.Products.FirstOrDefault(p => p.Id == id);
            if (existing == null) return NotFound();

            if (!string.IsNullOrEmpty(product.InternLowPrice))
                existing.InternLowPrice = product.InternLowPrice;

            if (!string.IsNullOrEmpty(product.InternHighPrice))
                existing.InternHighPrice = product.InternHighPrice;

            if (!string.IsNullOrEmpty(product.Description))
                existing.Description = product.Description;

            
            if (!string.IsNullOrEmpty(product.ExternLowPrice))
                existing.ExternLowPrice = product.ExternLowPrice;
            
            if (!string.IsNullOrEmpty(product.ExternHighPrice))
                existing.ExternHighPrice = product.ExternHighPrice;

            if (!string.IsNullOrEmpty(product.MailAddress))
                existing.MailAddress = product.MailAddress;

            if (!string.IsNullOrEmpty(product.TelephoneNumber))
                existing.TelephoneNumber = product.TelephoneNumber;

            if (!string.IsNullOrEmpty(product.TextFirst))
                existing.TextFirst = product.TextFirst;

            if (!string.IsNullOrEmpty(product.TextSecond))
                existing.TextSecond = product.TextSecond;

            if (!string.IsNullOrEmpty(product.TextThird))
                existing.TextThird = product.TextThird;



            _context.SaveChanges();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            if(product.IsActive){
                return BadRequest("Nu poți șterge un produs activ.");
            }

            _context.Products.Remove(product);
            _context.SaveChanges();
            return NoContent();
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
