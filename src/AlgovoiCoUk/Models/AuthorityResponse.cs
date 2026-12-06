using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;
using AlgovoiCoUk.Models.Enums;

namespace AlgovoiCoUk.Models;

/// <summary>
/// Standard authority response. Returned by GET / POST creates.
/// </summary>
public record AuthorityResponse
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("tenant_id")]
    public required Guid TenantId { get; init; }

    [JsonPropertyName("subscription_id")]
    public required Guid SubscriptionId { get; init; }

    [JsonPropertyName("chain")]
    public required string Chain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("customer_wallet_address")]
    public required string CustomerWalletAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("on_chain_address")]
    public required OnChainAddress OnChainAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("cap_amount_minor")]
    public required int CapAmountMinor { get; init; }

    [JsonPropertyName("cap_period_seconds")]
    public required int CapPeriodSeconds { get; init; }

    [JsonPropertyName("per_cycle_amount_minor")]
    public required int PerCycleAmountMinor { get; init; }

    [JsonPropertyName("asset")]
    public required string Asset
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("facilitator_address")]
    public required string FacilitatorAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("merchant_payout_address")]
    public required string MerchantPayoutAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required StatusAlgoVoiGatewayRecurringApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("cap_remaining_minor")]
    public required int CapRemainingMinor { get; init; }

    [JsonPropertyName("cycles_pulled")]
    public required int CyclesPulled { get; init; }

    [JsonPropertyName("cycles_failed")]
    public required int CyclesFailed { get; init; }

    [JsonPropertyName("next_cycle_due_at")]
    public required NextCycleDueAt NextCycleDueAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("last_pull_at")]
    public required LastPullAt LastPullAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("last_error")]
    public required LastError LastError
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("activated_at")]
    public required ActivatedAt ActivatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("revoked_at")]
    public required RevokedAt RevokedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("expires_at")]
    public required DateTimeOffset ExpiresAt { get; init; }

    [JsonPropertyName("metadata")]
    public required IReadOnlyDictionary<string, JsonElement> Metadata
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthorityResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && TenantId.ValueEquals(other.TenantId)
            && SubscriptionId.ValueEquals(other.SubscriptionId)
            && Chain.ValueEquals(other.Chain)
            && CustomerWalletAddress.ValueEquals(other.CustomerWalletAddress)
            && OnChainAddress.ValueEquals(other.OnChainAddress)
            && CapAmountMinor.ValueEquals(other.CapAmountMinor)
            && CapPeriodSeconds.ValueEquals(other.CapPeriodSeconds)
            && PerCycleAmountMinor.ValueEquals(other.PerCycleAmountMinor)
            && Asset.ValueEquals(other.Asset)
            && FacilitatorAddress.ValueEquals(other.FacilitatorAddress)
            && MerchantPayoutAddress.ValueEquals(other.MerchantPayoutAddress)
            && Status.ValueEquals(other.Status)
            && CapRemainingMinor.ValueEquals(other.CapRemainingMinor)
            && CyclesPulled.ValueEquals(other.CyclesPulled)
            && CyclesFailed.ValueEquals(other.CyclesFailed)
            && NextCycleDueAt.ValueEquals(other.NextCycleDueAt)
            && LastPullAt.ValueEquals(other.LastPullAt)
            && LastError.ValueEquals(other.LastError)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ActivatedAt.ValueEquals(other.ActivatedAt)
            && RevokedAt.ValueEquals(other.RevokedAt)
            && ExpiresAt.ValueEquals(other.ExpiresAt)
            && Metadata.ValueEquals(other.Metadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(TenantId);
        hash.AddValue(SubscriptionId);
        hash.AddValue(Chain);
        hash.AddValue(CustomerWalletAddress);
        hash.AddValue(OnChainAddress);
        hash.AddValue(CapAmountMinor);
        hash.AddValue(CapPeriodSeconds);
        hash.AddValue(PerCycleAmountMinor);
        hash.AddValue(Asset);
        hash.AddValue(FacilitatorAddress);
        hash.AddValue(MerchantPayoutAddress);
        hash.AddValue(Status);
        hash.AddValue(CapRemainingMinor);
        hash.AddValue(CyclesPulled);
        hash.AddValue(CyclesFailed);
        hash.AddValue(NextCycleDueAt);
        hash.AddValue(LastPullAt);
        hash.AddValue(LastError);
        hash.AddValue(CreatedAt);
        hash.AddValue(ActivatedAt);
        hash.AddValue(RevokedAt);
        hash.AddValue(ExpiresAt);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
