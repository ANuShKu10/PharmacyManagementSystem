using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Interfaces;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Repositories
{
    public class DrugRepository : IDrugRepository
    {
        private readonly PharmacyDbContext _context;

        public DrugRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<Drug> Add(Drug drug)
        {
            _context.Drugs.Add(drug);
            await _context.SaveChangesAsync();
            return drug;
        }

        public async Task<bool> Delete(int id)
        {
            var drug = await _context.Drugs.FindAsync(id);
            if (drug == null) return false;

            _context.Drugs.Remove(drug);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Drug>> GetAll()
        {
            return await _context.Drugs.Include(d => d.Supplier).ToListAsync();
        }

        public async Task<Drug?> GetById(int id)
        {
            return await _context.Drugs.Include(d => d.Supplier).FirstOrDefaultAsync(d => d.DrugId == id);
        }

        public async Task<Drug> Update(Drug drug)
        {
            _context.Drugs.Update(drug);
            await _context.SaveChangesAsync();
            return drug;
        }
    }
}
