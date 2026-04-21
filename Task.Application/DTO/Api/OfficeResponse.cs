using System.Collections.Generic;

namespace Task.Application.DTO.Api
{
    public class OfficeResponse
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public int CityCode { get; set; }
        public string? Uuid { get; set; }
        public string? Type { get; set; }
        public string CountryCode { get; set; } = string.Empty;
        public CoordinatesResponse Coordinates { get; set; } = new CoordinatesResponse();
        public AddressResponse Address { get; set; } = new AddressResponse();
        public string WorkTime { get; set; } = string.Empty;
        public List<PhoneResponse> Phones { get; set; } = new List<PhoneResponse>();
    }
}
