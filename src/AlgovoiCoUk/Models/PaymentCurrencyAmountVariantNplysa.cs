using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

/// <summary>
/// W3C PaymentCurrencyAmount: monetary value with ISO 4217 currency code.
/// <para>
/// Spec: https://www.w3.org/TR/payment-request/#dom-paymentcurrencyamount
/// </para>
/// </summary>
public record PaymentCurrencyAmountVariantNplysa
{
    /// <summary>
    /// Three-letter ISO 4217 currency code.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The monetary value.
    /// </summary>
    [JsonPropertyName("value")]
    public required double Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
