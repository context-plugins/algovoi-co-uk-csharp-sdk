using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// W3C PaymentShippingOption.
/// <para>
/// Spec: https://www.w3.org/TR/payment-request/#dom-paymentshippingoption
/// </para>
/// </summary>
public record PaymentShippingOption
{
    /// <summary>
    /// Unique identifier for the shipping option.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Human-readable description.
    /// </summary>
    [JsonPropertyName("label")]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Cost of this shipping option.
    /// </summary>
    [JsonPropertyName("amount")]
    public required PaymentCurrencyAmountPaymentShippingOption Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If true, the default option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selected")]
    public Selected? Selected { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
