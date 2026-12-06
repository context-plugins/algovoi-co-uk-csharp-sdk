using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

public record SessionStatusResponse
{
    [JsonPropertyName("jti")]
    public required string Jti
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("spend_cap_usd")]
    public required double SpendCapUsd { get; init; }

    [JsonPropertyName("spent_usd")]
    public required double SpentUsd { get; init; }

    [JsonPropertyName("remaining_usd")]
    public required double RemainingUsd { get; init; }

    [JsonPropertyName("active")]
    public required bool Active { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
