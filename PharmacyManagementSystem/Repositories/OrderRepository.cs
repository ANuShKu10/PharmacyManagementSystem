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
    // The Repository Layer handles ALL direct database queries.
    // If you need to change from SQL Server to Oracle or MongoDB later, 
    // you ONLY rewrite these files, not the Services or Controllers.
    public class OrderRepository : IOrderRepository
    {
        private readonly PharmacyDbContext _context;

        public OrderRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<Order> Add(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<List<Order>> GetAll()
        {
            // .Include() is Entity Framework's way of doing a SQL JOIN. 
            // We tell it to fetch the Order, JOIN the Doctor details, 
            // JOIN the OrderItems (Receipt lines), and JOIN the specific Drug for each Item.
            return await _context.Orders
                .Include(o => o.Doctor)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Drug)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync(); // ToListAsync actually fires the SQL query to the database.
        }

        public async Task<List<Order>> GetByDoctor(int doctorId)
        {
            return await _context.Orders
                .Where(o => o.DoctorId == doctorId)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Drug)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<Order?> GetById(int id)
        {
            return await _context.Orders
                .Include(o => o.Doctor)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Drug)
                .FirstOrDefaultAsync(o => o.OrderId == id);
        }

        public async Task<Order> SetPickedUp(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = OrderStatus.PickedUp;
                order.PickedUpDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
            return order!;
        }

        public async Task<Order> SetVerified(int id, int adminId)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = OrderStatus.Verified;
                order.VerifiedBy = adminId;
                await _context.SaveChangesAsync();
            }
            return order!;
        }

        public async Task<Order> UpdateStatus(int id, OrderStatus status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
            }
            return order!;
        }

        public async Task<Order> Update(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
            return order;
        }
    }
}
