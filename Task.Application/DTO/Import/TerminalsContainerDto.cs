using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Task.Application.DTO.Import
{
    public class TerminalsContainerDto
    {
        [JsonPropertyName("terminal")]
        public List<TerminalDto>? Terminal { get; set; }
    }
}