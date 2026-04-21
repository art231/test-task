using System.ComponentModel.DataAnnotations;
using Task.Domain.ValueObjects;

namespace Task.Domain.Entities
{
    public class Office
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        public string? Code { get; set; }

        public int CityCode { get; set; }

        [MaxLength(100)]
        public string? Uuid { get; set; }

        public OfficeType? Type { get; set; }

        [Required]
        [MaxLength(50)]
        public string CountryCode { get; set; } = string.Empty;

        [Required]
        public Coordinates Coordinates { get; set; } = new Coordinates();

        [MaxLength(100)]
        public string? AddressRegion { get; set; }

        [MaxLength(100)]
        public string? AddressCity { get; set; }

        [MaxLength(500)]
        public string? AddressStreet { get; set; }

        [MaxLength(100)]
        public string? AddressHouseNumber { get; set; }

        public int? AddressApartment { get; set; }

        [Required]
        [MaxLength(1000)]
        public string WorkTime { get; set; } = string.Empty;

        public ICollection<Phone> Phones { get; set; } = new List<Phone>();

        public Office() { }
    }
}