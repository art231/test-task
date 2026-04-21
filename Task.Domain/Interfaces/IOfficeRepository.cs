using Task.Domain.Entities;

namespace Task.Domain.Interfaces
{
    public interface IOfficeRepository
    {
        Task<IEnumerable<Office>> GetByCityAsync(string city);
        Task<IEnumerable<Office>> GetByCityIdAsync(int cityId);
    }
}
