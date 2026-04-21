using System.Text.Json.Serialization;

namespace Task.Application.DTO.Import
{
    public class CityDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("cityID")]
        public int? CityID { get; set; }

        [JsonPropertyName("latitude")]
        public string? Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public string? Longitude { get; set; }

        [JsonPropertyName("terminals")]
        public TerminalsContainerDto? Terminals { get; set; }
    }
}