using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

public record PayoutCreateResponse
{
    [JsonPropertyName("payout_id")]
    public required string PayoutId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("tx_id")]
    public required string TxId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("network")]
    public required string Network
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("amount_usd_cents")]
    public required int AmountUsdCents { get; init; }

    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
