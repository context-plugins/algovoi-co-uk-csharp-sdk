using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// W3C PaymentResponse: user's chosen payment method + approval.
/// <para>
/// For AlgoVoi crypto payments, <c>details</c> contains a CryptoPaymentResponse
/// struct (see ap2_ext_crypto.py) with tx_id, network, and note field.
/// </para>
/// <para>
/// Spec: https://www.w3.org/TR/payment-request/#paymentresponse-interface
/// </para>
/// </summary>
public record PaymentResponseVariantXjyqaj
{
    /// <summary>
    /// Unique ID from the original PaymentRequest.
    /// </summary>
    [JsonPropertyName("request_id")]
    public required string RequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The payment method chosen by the user.
    /// </summary>
    [JsonPropertyName("method_name")]
    public required string MethodName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Payment-method-specific transaction data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("details")]
    public Details? Details { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shipping_address")]
    public ShippingAddress? ShippingAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shipping_option")]
    public ShippingOption? ShippingOption { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payer_name")]
    public PayerName? PayerName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payer_email")]
    public PayerEmail? PayerEmail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payer_phone")]
    public PayerPhone? PayerPhone { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
