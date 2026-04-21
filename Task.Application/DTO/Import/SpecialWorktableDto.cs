using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Task.Application.DTO.Import
{
    public class SpecialWorktableDto
    {
        [JsonPropertyName("receive")]
        public List<string>? Receive { get; set; }

        [JsonPropertyName("giveout")]
        public List<string>? Giveout { get; set; }
    }
}