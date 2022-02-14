
using EmpWebApp.Interfaces;
using EmpWebApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmpWebApp.Repositories
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly EmployeeDbContext _context;

        public SupplierRepository(EmployeeDbContext context)
        {
            _context = context;
        }
        public async Task<Supplier> DeleteAsync(int Id)
        {
            var supplier = await _context.Suppliers.FindAsync(Id);
            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();

            return supplier;
        }

        public async Task<List<Supplier>> GetAllAsync()
        {
            return await _context.Suppliers.ToListAsync();
        }

        public async Task<Supplier> GetByIdAsync(int Id)
        {
            return await _context.Suppliers.FirstOrDefaultAsync(c => c.SupplierId == Id);
            //return await _context.Suppliers.Include(s=>s.SupplierId==Id);           
        }

        public async Task<List<Supplier>> InsertAsync(Supplier supplier)
        {
            if (supplier.SupplierId == 0)
                _context.Add(supplier);
            else
                _context.Update(supplier);
            await _context.SaveChangesAsync();
            return new List<Supplier>();
        }

        
    }
}
