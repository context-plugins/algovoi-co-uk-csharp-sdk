using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

/// <summary>
/// The data contents of a PaymentMandate.
/// <para>
/// Spec source: ap2/types/mandate.py
/// </para>
/// </summary>
public record PaymentMandateContents
{
    /// <summary>
    /// Unique identifier for this payment mandate.
    /// </summary>
    [JsonPropertyName("payment_mandate_id")]
    public required string PaymentMandateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unique identifier for the payment request.
    /// </summary>
    [JsonPropertyName("payment_details_id")]
    public required string PaymentDetailsId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The total payment amount.
    /// </summary>
    [JsonPropertyName("payment_details_total")]
    public required PaymentItemVariantCcydls PaymentDetailsTotal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The payment response containing details of the chosen payment method.
    /// </summary>
    [JsonPropertyName("payment_response")]
    public required PaymentResponsePaymentMandateContents PaymentResponse
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Identifier for the merchant.
    /// </summary>
    [JsonPropertyName("merchant_agent")]
    public required string MerchantAgent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creation time of the mandate, in ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public string? Timestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
