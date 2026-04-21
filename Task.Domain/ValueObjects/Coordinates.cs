using System.ComponentModel.DataAnnotations;

namespace Task.Domain.ValueObjects
{
    public class Coordinates
    {
        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }

        public Coordinates() { }

        public Coordinates(double latitude, double longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }
    }
}