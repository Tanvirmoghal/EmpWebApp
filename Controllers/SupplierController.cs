using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EmpWebApp.Models;
using Microsoft.AspNetCore.Identity;

namespace EmpWebApp.Controllers
{
    public class SupplierController : Controller
    {
        private readonly EmployeeDbContext _context;


        public SupplierController(EmployeeDbContext context)
        {
            _context = context;
        }

        // GET: Supplier
        public async Task<IActionResult> Index()
        {
            return View(await _context.Suppliers.ToListAsync());
        }



        // GET: Supplier/AddOrEdit
        public IActionResult AddOrEdit(int Id = 0)
        {
            if (Id == 0)
                return View(new Supplier());
            else
                return View(_context.Suppliers.Find(Id));
        }

        // POST: Supplier/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrEdit([Bind("SupplierId,SupplierCode,SupplierName,Address,ContactPerson,ContactNo,SupplierType")] Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                if (supplier.SupplierId == 0)
                    _context.Add(supplier);
                else
                    _context.Update(supplier);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }


        // POST: Supplier/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}
