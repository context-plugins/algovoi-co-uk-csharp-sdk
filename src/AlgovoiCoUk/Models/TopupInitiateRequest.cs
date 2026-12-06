using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Core.Validation.Attributes;

namespace AlgovoiCoUk.Models;

public record TopupInitiateRequest
{
    /// <summary>
    /// Top-up amount in GBP pence
    /// </summary>
    [JsonPropertyName("amount_minor")]
    [ExclusiveMinimum(0)]
    public required int AmountMinor { get; init; }

    /// <summary>
    /// URL to redirect after PayPal approval
    /// </summary>
    [JsonPropertyName("return_url")]
    public required string ReturnUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// URL to redirect on cancellation
    /// </summary>
    [JsonPropertyName("cancel_url")]
    public required string CancelUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
