using System.Collections.Generic;

namespace Task.Application.DTO.Import
{
    public class OfficeImportDto
    {
        public string? Code { get; set; }
        public int CityCode { get; set; }
        public string? Uuid { get; set; }
        public string? Type { get; set; }
        public string? CountryCode { get; set; }
        public CoordinatesImportDto? Coordinates { get; set; }
        public AddressImportDto? Address { get; set; }
        public string? WorkTime { get; set; }
        public List<PhoneImportDto>? Phones { get; set; }
    }
}
