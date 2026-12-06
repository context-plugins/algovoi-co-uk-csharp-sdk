using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Core.Validation.Attributes;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record MandatePayRequest
{
    /// <summary>
    /// UUID of the merchant tenant
    /// </summary>
    [JsonPropertyName("tenant_id")]
    public required Guid TenantId { get; init; }

    /// <summary>
    /// UUID of the resource to pay for
    /// </summary>
    [JsonPropertyName("resource_id")]
    public required Guid ResourceId { get; init; }

    /// <summary>
    /// Agent-supplied spending ceiling in GBP pence (self-guard). 0 = no agent cap (mandate's own balance/period cap still applies).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_amount_minor")]
    [Minimum(0)]
    public int? MaxAmountMinor { get; init; } = 0;

    /// <summary>
    /// Optional human-readable label for the charge ledger
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public Description? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
