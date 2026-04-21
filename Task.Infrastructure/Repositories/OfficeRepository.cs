using Microsoft.EntityFrameworkCore;
using Task.Domain.Entities;
using Task.Domain.Interfaces;
using Task.Infrastructure.Data;

namespace Task.Infrastructure.Repositories
{
    public class OfficeRepository : IOfficeRepository
    {
        private readonly AppDbContext _context;

        public OfficeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Office>> GetByCityIdAsync(int cityId)
        {
            return await _context.Offices
                .Include(o => o.Phones)
                .Where(o => o.CityCode == cityId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Office>> GetByCityAsync(string city)
        {
            return await _context.Offices
                .Include(o => o.Phones)
                .Where(o => o.AddressCity != null && o.AddressCity.ToLower().Contains(city.ToLower()))
                .ToListAsync();
        }
    }
}
