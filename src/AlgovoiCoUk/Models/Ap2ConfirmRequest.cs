using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AlgovoiCoUk.Models;

/// <summary>
/// POST /ap2/confirm — agent confirms on-chain tx_id.
/// </summary>
public record Ap2ConfirmRequest
{
    [JsonPropertyName("payment_id")]
    public required Guid PaymentId { get; init; }

    [JsonPropertyName("tx_id")]
    [StringLength(128, MinimumLength = 1)]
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
}
