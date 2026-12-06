using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Core.Validation.Attributes;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record DynamicPaymentLinkCreate
{
    /// <summary>
    /// Amount in major currency units, e.g. 49.99 for £49.99
    /// </summary>
    [JsonPropertyName("amount")]
    [ExclusiveMinimum(0)]
    public required double Amount { get; init; }

    /// <summary>
    /// ISO 4217 currency code, e.g. GBP
    /// </summary>
    [JsonPropertyName("currency")]
    [StringLength(3, MinimumLength = 3)]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Item / order description shown on the checkout page
    /// </summary>
    [JsonPropertyName("label")]
    [StringLength(255, MinimumLength = 1)]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Force a specific network, e.g. 'algorand_mainnet'. Defaults to the tenant's first configured network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preferred_network")]
    public PreferredNetwork? PreferredNetwork { get; init; }

    /// <summary>
    /// URL to redirect the buyer to after payment is confirmed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirect_url")]
    public RedirectUrlAlgoVoiGatewayPaymentLinksApi? RedirectUrl { get; init; }

    /// <summary>
    /// Link lifetime in seconds (60–86400). Default: 86400 (24 h).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expires_in_seconds")]
    [Minimum(60)]
    [Maximum(86400)]
    public int? ExpiresInSeconds { get; init; } = 86400;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
