using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

public record TopupInitiateResponse
{
    [JsonPropertyName("mandate_id")]
    public required Guid MandateId { get; init; }

    [JsonPropertyName("paypal_order_id")]
    public required string PaypalOrderId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("approval_url")]
    public required string ApprovalUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("amount_minor")]
    public required int AmountMinor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
