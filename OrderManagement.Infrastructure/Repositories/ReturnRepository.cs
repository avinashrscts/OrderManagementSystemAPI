using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Data;
using OrderManagement.Infrastructure.Interfaces;

namespace OrderManagement.Infrastructure.Repositories
{
   
    public class ReturnRepository : IReturnRepository
    {
        private readonly OrderDbContext _context;

        public ReturnRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<ReturnRequest> AddAsync(ReturnRequest request)
        {
            _context.ReturnRequests.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task UpdateAsync(ReturnRequest request)
        {
            _context.ReturnRequests.Update(request);
            await _context.SaveChangesAsync();
        }

        public async Task<ReturnRequest?> GetByIdAsync(int id)
        {
            return await _context.ReturnRequests.FindAsync(id);
        }

        public async Task<IEnumerable<ReturnRequest>> GetAllAsync()
        {
            return await _context.ReturnRequests.ToListAsync();
        }

        public async Task<IEnumerable<ReturnRequest>> GetByCustomerAsync(int customerId)
        {
            return await _context.ReturnRequests
                .Where(r => r.CustomerId == customerId)
                .ToListAsync();
        }
    }

}
