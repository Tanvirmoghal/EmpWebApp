using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EmpWebApp.Models;

namespace EmpWebApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly EmployeeDbContext _context;

        public ProductController(EmployeeDbContext context)
        {
            _context = context;
        }

        // GET: Product
        public async Task<IActionResult> Index()
        {
            return View(await _context.Products.ToListAsync());
        }


        // GET: Product/AddOrEdit
        public IActionResult AddOrEdit(int Id=0)
        {
            if (Id == 0)
            {
                return View(new Product());
            }
            else
            {
                return View(_context.Products.Find(Id));
            }
            
        }

        // POST: Product/AddOrEdit
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrEdit([Bind("ProductId,ProductCode,ProductName,ProductType,UnitPrice,VATPer,Status")] Product product)
        {
            if (ModelState.IsValid)
            {
                if (product.ProductId == 0)
                {
                    product.Status = 0;
                    _context.Add(product);
                }
                else
                {
                    product.Status = 1;
                    _context.Update(product);
                }
                
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }


        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(string pCode)
        {
            return _context.Products.Any(e => e.ProductCode == pCode);
        }
    }
}
