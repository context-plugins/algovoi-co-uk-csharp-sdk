using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Validation.Attributes;

namespace AlgovoiCoUk.Models;

/// <summary>
/// POST /v1/recurring/authorities request body.
/// </summary>
public record AuthorityCreate
{
    [JsonPropertyName("subscription_id")]
    public required Guid SubscriptionId { get; init; }

    [JsonPropertyName("chain")]
    public required string Chain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("customer_wallet_address")]
    [StringLength(128, MinimumLength = 1)]
    public required string CustomerWalletAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("cap_amount_minor")]
    [ExclusiveMinimum(0)]
    public required int CapAmountMinor { get; init; }

    [JsonPropertyName("cap_period_seconds")]
    [Minimum(86400)]
    public required int CapPeriodSeconds { get; init; }

    [JsonPropertyName("per_cycle_amount_minor")]
    [ExclusiveMinimum(0)]
    public required int PerCycleAmountMinor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("asset")]
    [StringLength(16, MinimumLength = 1)]
    public string? Asset { get; init; } = "USDC";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, JsonElement>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    public virtual bool Equals(AuthorityCreate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubscriptionId.ValueEquals(other.SubscriptionId)
            && Chain.ValueEquals(other.Chain)
            && CustomerWalletAddress.ValueEquals(other.CustomerWalletAddress)
            && CapAmountMinor.ValueEquals(other.CapAmountMinor)
            && CapPeriodSeconds.ValueEquals(other.CapPeriodSeconds)
            && PerCycleAmountMinor.ValueEquals(other.PerCycleAmountMinor)
            && Asset.ValueEquals(other.Asset)
            && Metadata.ValueEquals(other.Metadata);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubscriptionId);
        hash.AddValue(Chain);
        hash.AddValue(CustomerWalletAddress);
        hash.AddValue(CapAmountMinor);
        hash.AddValue(CapPeriodSeconds);
        hash.AddValue(PerCycleAmountMinor);
        hash.AddValue(Asset);
        hash.AddValue(Metadata);

        return hash.ToHashCode();
    }
}
