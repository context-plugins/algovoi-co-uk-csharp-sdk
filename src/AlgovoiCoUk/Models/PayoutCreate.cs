using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Core.Validation.Attributes;

namespace AlgovoiCoUk.Models;

public record PayoutCreate
{
    /// <summary>
    /// Destination wallet address
    /// </summary>
    [JsonPropertyName("to_address")]
    [StringLength(128, MinimumLength = 1)]
    public required string ToAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Amount in major currency units, e.g. 9.90
    /// </summary>
    [JsonPropertyName("amount")]
    [ExclusiveMinimum(0)]
    public required double Amount { get; init; }

    /// <summary>
    /// ISO 4217 — must be USD for now
    /// </summary>
    [JsonPropertyName("currency")]
    [StringLength(3, MinimumLength = 3)]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Target chain, e.g. algorand_mainnet
    /// </summary>
    [JsonPropertyName("network")]
    public required string Network
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Caller idempotency key
    /// </summary>
    [JsonPropertyName("reference")]
    [StringLength(256, MinimumLength = 1)]
    public required string Reference
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
