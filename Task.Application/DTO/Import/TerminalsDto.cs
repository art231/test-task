using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Task.Application.DTO.Import
{
    public class TerminalsRootDto
    {
        [JsonPropertyName("city")]
        public List<CityDto>? City { get; set; }
    }
}
