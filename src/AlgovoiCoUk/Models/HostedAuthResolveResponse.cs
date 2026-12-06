using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record HostedAuthResolveResponse
{
    [JsonPropertyName("authority_id")]
    public required Guid AuthorityId { get; init; }

    [JsonPropertyName("chain")]
    public required string Chain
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

    [JsonPropertyName("customer_wallet_address")]
    public required string CustomerWalletAddress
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

    [JsonPropertyName("expires_at")]
    public required DateTimeOffset ExpiresAt { get; init; }

    [JsonPropertyName("customer_signing_payload")]
    public required IReadOnlyDictionary<string, JsonElement> CustomerSigningPayload
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Subset of merchant info safe to expose on a public endpoint.
    /// </summary>
    [JsonPropertyName("merchant")]
    public required HostedAuthMerchant Merchant
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirect_url")]
    public RedirectUrl? RedirectUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HostedAuthResolveResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthorityId.ValueEquals(other.AuthorityId)
            && Chain.ValueEquals(other.Chain)
            && CapAmountMinor.ValueEquals(other.CapAmountMinor)
            && CapPeriodSeconds.ValueEquals(other.CapPeriodSeconds)
            && PerCycleAmountMinor.ValueEquals(other.PerCycleAmountMinor)
            && Asset.ValueEquals(other.Asset)
            && CustomerWalletAddress.ValueEquals(other.CustomerWalletAddress)
            && FacilitatorAddress.ValueEquals(other.FacilitatorAddress)
            && MerchantPayoutAddress.ValueEquals(other.MerchantPayoutAddress)
            && ExpiresAt.ValueEquals(other.ExpiresAt)
            && CustomerSigningPayload.ValueEquals(other.CustomerSigningPayload)
            && Merchant.ValueEquals(other.Merchant)
            && RedirectUrl.ValueEquals(other.RedirectUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthorityId);
        hash.AddValue(Chain);
        hash.AddValue(CapAmountMinor);
        hash.AddValue(CapPeriodSeconds);
        hash.AddValue(PerCycleAmountMinor);
        hash.AddValue(Asset);
        hash.AddValue(CustomerWalletAddress);
        hash.AddValue(FacilitatorAddress);
        hash.AddValue(MerchantPayoutAddress);
        hash.AddValue(ExpiresAt);
        hash.AddValue(CustomerSigningPayload);
        hash.AddValue(Merchant);
        hash.AddValue(RedirectUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
