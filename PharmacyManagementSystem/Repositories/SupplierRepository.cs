using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Interfaces;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Repositories
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly PharmacyDbContext _context;

        public SupplierRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<Supplier> Add(Supplier supplier)
        {
            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
            return supplier;
        }

        public async Task<bool> Delete(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null) return false;

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Supplier>> GetAll()
        {
            return await _context.Suppliers.Include(s => s.Drugs).ToListAsync();
        }

        public async Task<Supplier?> GetById(int id)
        {
            return await _context.Suppliers.Include(s => s.Drugs).FirstOrDefaultAsync(s => s.SupplierId == id);
        }

        public async Task<Supplier> Update(Supplier supplier)
        {
            _context.Suppliers.Update(supplier);
            await _context.SaveChangesAsync();
            return supplier;
        }
    }
}
