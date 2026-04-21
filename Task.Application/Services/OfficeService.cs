using Task.Application.DTO.Api;
using Task.Application.Interfaces;
using Task.Domain.Entities;
using Task.Domain.Interfaces;

namespace Task.Application.Services
{
    public class OfficeService : IOfficeService
    {
        private readonly IOfficeRepository _officeRepository;

        public OfficeService(IOfficeRepository officeRepository)
        {
            _officeRepository = officeRepository;
        }

        public async Task<IEnumerable<OfficeResponse>> SearchByCityAsync(string city)
        {
            var offices = await _officeRepository.GetByCityAsync(city);
            return offices.Select(MapToResponse);
        }

        public async Task<IEnumerable<OfficeResponse>> SearchByCityIdAsync(int cityId)
        {
            var offices = await _officeRepository.GetByCityIdAsync(cityId);
            return offices.Select(MapToResponse);
        }


        private OfficeResponse MapToResponse(Office office)
        {
            return new OfficeResponse
            {
                Id = office.Id,
                Code = office.Code,
                CityCode = office.CityCode,
                Uuid = office.Uuid,
                Type = office.Type?.ToString(),
                CountryCode = office.CountryCode,
                Coordinates = new CoordinatesResponse
                {
                    Latitude = office.Coordinates.Latitude,
                    Longitude = office.Coordinates.Longitude
                },
                Address = new AddressResponse
                {
                    Region = office.AddressRegion,
                    City = office.AddressCity,
                    Street = office.AddressStreet,
                    HouseNumber = office.AddressHouseNumber,
                    Apartment = office.AddressApartment
                },
                WorkTime = office.WorkTime,
                Phones = office.Phones.Select(p => new PhoneResponse
                {
                    Id = p.Id,
                    Number = p.PhoneNumber,
                    Description = p.Additional
                }).ToList()
            };
        }
    }
}
