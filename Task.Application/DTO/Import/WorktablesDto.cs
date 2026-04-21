using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Task.Application.DTO.Import
{
    public class WorktablesDto
    {
        [JsonPropertyName("worktable")]
        public List<WorktableDto>? Worktable { get; set; }

        [JsonPropertyName("specialWorktable")]
        public SpecialWorktableDto? SpecialWorktable { get; set; }
    }
}