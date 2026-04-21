using Task.Application.DTO.Api;

namespace Task.Application.Interfaces
{
    public interface IOfficeService
    {
        /// <summary>
        /// Поиск офисов по городу
        /// </summary>
        Task<IEnumerable<OfficeResponse>> SearchByCityAsync(string city);

        /// <summary>
        /// Поиск офисов по идентификатору города
        /// </summary>
        Task<IEnumerable<OfficeResponse>> SearchByCityIdAsync(int cityId);
    }
}
