using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Models.Enums;

namespace AlgovoiCoUk.Models;

public record Ap2IntentResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intent_id")]
    public Guid? IntentId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAp2IntentResponse? Status { get; init; } = StatusAp2IntentResponse.Accepted;

    [JsonPropertyName("expires_at")]
    public required string ExpiresAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
