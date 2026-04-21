using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Task.Application.DTO.Import
{
    public class TerminalDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("address")]
        public string? Address { get; set; }

        [JsonPropertyName("fullAddress")]
        public string? FullAddress { get; set; }

        [JsonPropertyName("latitude")]
        public string? Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public string? Longitude { get; set; }

        [JsonPropertyName("isOffice")]
        public bool IsOffice { get; set; }

        [JsonPropertyName("isPVZ")]
        public bool IsPVZ { get; set; }

        [JsonPropertyName("cashOnDelivery")]
        public bool CashOnDelivery { get; set; }

        [JsonPropertyName("phones")]
        public List<PhoneItemDto>? Phones { get; set; }

        [JsonPropertyName("mainPhone")]
        public string? MainPhone { get; set; }

        [JsonPropertyName("worktables")]
        public WorktablesDto? Worktables { get; set; }
    }
}