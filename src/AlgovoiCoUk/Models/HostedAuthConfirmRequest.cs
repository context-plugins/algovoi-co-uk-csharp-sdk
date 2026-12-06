using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record HostedAuthConfirmRequest
{
    [JsonPropertyName("on_chain_address")]
    [StringLength(200, MinimumLength = 1)]
    public required string OnChainAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_chain_tx_id")]
    public OnChainTxId? OnChainTxId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("first_cycle_due_at")]
    public FirstCycleDueAt? FirstCycleDueAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
