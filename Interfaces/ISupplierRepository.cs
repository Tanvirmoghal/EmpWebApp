using EmpWebApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmpWebApp.Interfaces
{
    public interface ISupplierRepository
    {
       Task< List<Supplier>> GetAllAsync();
        Task<Supplier> GetByIdAsync(int Id);
        Task<List<Supplier>> InsertAsync(Supplier supplier);
        Task<Supplier> DeleteAsync(int Id);
    }
}
