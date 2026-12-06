using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

public record TopupCaptureResponse
{
    [JsonPropertyName("mandate_id")]
    public required Guid MandateId { get; init; }

    [JsonPropertyName("new_balance_minor")]
    public required int NewBalanceMinor { get; init; }

    [JsonPropertyName("added_minor")]
    public required int AddedMinor { get; init; }

    [JsonPropertyName("paypal_order_id")]
    public required string PaypalOrderId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
