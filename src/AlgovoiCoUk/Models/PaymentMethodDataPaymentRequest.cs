using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// W3C PaymentMethodData: identifies a payment method and method-specific data.
/// <para>
/// For AlgoVoi crypto payments, <c>supported_methods</c> is set to the AlgoVoi
/// crypto extension URI (https://api.algovoi.co.uk/ap2/extensions/crypto-algo/v1)
/// and <c>data</c> contains the CryptoPaymentDetails struct (see ap2_ext_crypto.py).
/// </para>
/// <para>
/// Spec: https://www.w3.org/TR/payment-request/#dom-paymentmethoddata
/// </para>
/// </summary>
public record PaymentMethodDataPaymentRequest
{
    /// <summary>
    /// A string identifying the payment method.
    /// </summary>
    [JsonPropertyName("supported_methods")]
    public required string SupportedMethods
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Payment method specific details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public Data? Data { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
