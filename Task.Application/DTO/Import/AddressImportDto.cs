namespace Task.Application.DTO.Import
{
    public class AddressImportDto
    {
        public string? Region { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? HouseNumber { get; set; }
        public int? Apartment { get; set; }
    }
}