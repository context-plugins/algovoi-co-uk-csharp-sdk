using System.Text.Json.Serialization;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// POST /v1/recurring/authorities/{id}/resume request body.
/// </summary>
public record AuthorityResumeRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cycle_due_at")]
    public NextCycleDueAt? NextCycleDueAt { get; init; }
}
