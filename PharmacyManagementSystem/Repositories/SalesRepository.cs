using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Interfaces;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Repositories
{
    public class SalesRepository : ISalesRepository
    {
        private readonly PharmacyDbContext _context;

        public SalesRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<List<SaleRecord>> GetByDateRange(DateTime from, DateTime to)
        {
            var completedOrders = await _context.Orders
                .Include(o => o.Doctor)
                .Include(o => o.OrderItems)
                .Where(o => (o.Status == OrderStatus.Verified || o.Status == OrderStatus.PickedUp) 
                         && o.OrderDate >= from && o.OrderDate <= to)
                .OrderBy(o => o.OrderDate)
                .ToListAsync();

            return completedOrders.Select(o => new SaleRecord
            {
                OrderId = o.OrderId,
                DoctorName = o.Doctor?.Name ?? "Unknown",
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                ItemCount = o.OrderItems.Sum(oi => oi.Quantity)
            }).ToList();
        }

        public async Task<List<SaleRecord>> GetSales()
        {
            var completedOrders = await _context.Orders
                .Include(o => o.Doctor)
                .Include(o => o.OrderItems)
                .Where(o => o.Status == OrderStatus.Verified || o.Status == OrderStatus.PickedUp)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return completedOrders.Select(o => new SaleRecord
            {
                OrderId = o.OrderId,
                DoctorName = o.Doctor?.Name ?? "Unknown",
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                ItemCount = o.OrderItems.Sum(oi => oi.Quantity)
            }).ToList();
        }
    }
}
