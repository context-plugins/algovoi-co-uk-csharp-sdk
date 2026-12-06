using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// Body for POST /checkout/{token}/verify (gateway-side, unauthenticated).
/// </summary>
public record CheckoutVerifyRequest
{
    [JsonPropertyName("tx_id")]
    [StringLength(100, MinimumLength = 10)]
    public required string TxId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("chain")]
    public Chain? Chain { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
