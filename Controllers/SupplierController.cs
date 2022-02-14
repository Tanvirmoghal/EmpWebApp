using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EmpWebApp.Models;
using Microsoft.AspNetCore.Identity;
using EmpWebApp.Interfaces;

namespace EmpWebApp.Controllers
{
    public class SupplierController : Controller
    {
       // private readonly EmployeeDbContext _context;
        private readonly ISupplierRepository _supRepos;


        public SupplierController(ISupplierRepository supplierRepository)  //, IGenericService<Supplier> genericService
        {
            _supRepos = supplierRepository;
           // _genericService = genericService;
        }

        // GET: Supplier
        public async Task<IActionResult> Index()
        {
            return View(await _supRepos.GetAllAsync());
        }



        // GET: Supplier/AddOrEdit
        public async Task<IActionResult> AddOrEdit(int Id = 0)
        {
            if (Id == 0)
                return View(new Supplier());
            else
                return View(_supRepos.GetByIdAsync(Id));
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
                await _supRepos.InsertAsync(supplier);
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }


        // POST: Supplier/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int Id)
        {
            await _supRepos.DeleteAsync(Id);
            return RedirectToAction(nameof(Index));
        }

    }
}
