using Microsoft.EntityFrameworkCore;
using Ogani.WebApp.DataAccess.Contexts;
using Ogani.WebApp.DataAccess.Interfaces;
using Ogani.WebApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DataAccess.Concretes.EFCore
{
    public class EFCoreOrderRepository : IOrderRepository
    {
        private readonly OganiDbContext _context;

        public EFCoreOrderRepository(OganiDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Order order)
            => await _context.Orders.AddAsync(order);

        public async Task<Order?> GetOrderByIdAsync(int id)
            => await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);

        public IQueryable<Order> GetUserOrdersQuery(string userId)
            => _context.Orders.Where(o => o.UserId == userId).AsNoTracking();
    }
}
