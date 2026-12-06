using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Models.AnyOf;
using AlgovoiCoUk.Models.Enums;

namespace AlgovoiCoUk.Models;

/// <summary>
/// GET /ap2/status/{cart_id}
/// </summary>
public record Ap2StatusResponse
{
    [JsonPropertyName("cart_id")]
    public required string CartId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intent_id")]
    public IntentId? IntentId { get; init; }

    [JsonPropertyName("mandate_chain_status")]
    public required MandateChainStatus MandateChainStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("network")]
    public Network? Network { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tx_id")]
    public TxId? TxId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expires_at")]
    public ExpiresAt? ExpiresAt { get; init; }
}
