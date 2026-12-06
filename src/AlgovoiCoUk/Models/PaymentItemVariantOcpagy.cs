using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// W3C PaymentItem: an item for purchase and its price.
/// <para>
/// Spec: https://www.w3.org/TR/payment-request/#dom-paymentitem
/// </para>
/// </summary>
public record PaymentItemVariantOcpagy
{
    /// <summary>
    /// Human-readable description of the item.
    /// </summary>
    [JsonPropertyName("label")]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The monetary amount of the item.
    /// </summary>
    [JsonPropertyName("amount")]
    public required PaymentCurrencyAmountPaymentItem Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If true, the amount is not final.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pending")]
    public Pending? Pending { get; init; }

    /// <summary>
    /// The refund duration for this item, in days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("refund_period")]
    public int? RefundPeriod { get; init; } = 30;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
