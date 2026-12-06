using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// W3C PaymentOptions: which payer details to collect.
/// <para>
/// Spec: https://www.w3.org/TR/payment-request/#dom-paymentoptions
/// </para>
/// </summary>
public record PaymentOptionsPaymentRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request_payer_name")]
    public RequestPayerName? RequestPayerName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request_payer_email")]
    public RequestPayerEmail? RequestPayerEmail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request_payer_phone")]
    public RequestPayerPhone? RequestPayerPhone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request_shipping")]
    public RequestShipping? RequestShipping { get; init; }

    /// <summary>
    /// <c>shipping</c>, <c>delivery</c>, or <c>pickup</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shipping_type")]
    public ShippingType? ShippingType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
