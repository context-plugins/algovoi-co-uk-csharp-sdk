using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// W3C PaymentDetailsModifier: method-specific price adjustments.
/// <para>
/// Spec: https://www.w3.org/TR/payment-request/#dom-paymentdetailsmodifier
/// </para>
/// </summary>
public record PaymentDetailsModifierPaymentDetailsInit
{
    /// <summary>
    /// The payment method ID that this modifier applies to.
    /// </summary>
    [JsonPropertyName("supported_methods")]
    public required string SupportedMethods
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Overrides the original item total.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public Total? Total { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additional_display_items")]
    public AdditionalDisplayItems? AdditionalDisplayItems { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public DataPaymentDetailsModifier? Data { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
