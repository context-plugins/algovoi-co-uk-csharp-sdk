using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

public record ActionRefRequest
{
    /// <summary>
    /// DID or URL identifying the agent (e.g. did:web:api.example.com)
    /// </summary>
    [JsonPropertyName("agent_id")]
    public required string AgentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Dot-namespaced action class (e.g. payment.authorize)
    /// </summary>
    [JsonPropertyName("action_type")]
    public required string ActionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Chain-scoped target (e.g. base:0xabc...)
    /// </summary>
    [JsonPropertyName("scope")]
    public required string Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unix timestamp in integer milliseconds — NOT float
    /// </summary>
    [JsonPropertyName("timestamp_ms")]
    public required int TimestampMs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
