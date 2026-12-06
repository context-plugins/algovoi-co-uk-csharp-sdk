using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Validation.Attributes;
using AlgovoiCoUk.Models.AnyOf;
using AlgovoiCoUk.Models.Enums;

namespace AlgovoiCoUk.Models;

/// <summary>
/// Request body for POST /v1/subscriptions.
/// </summary>
public record SubscriptionCreate
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customer_id")]
    public CustomerId? CustomerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customer")]
    public Customer? Customer { get; init; }

    /// <summary>
    /// Major-units fiat (e.g. 49.99 GBP) or USDC.
    /// </summary>
    [JsonPropertyName("amount")]
    [ExclusiveMinimum(0)]
    public required double Amount { get; init; }

    /// <summary>
    /// ISO 4217 (3-letter) or 'USDC'.
    /// </summary>
    [JsonPropertyName("currency")]
    [StringLength(4, MinimumLength = 3)]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Override tenant's default network for this sub.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("chain")]
    public Chain? Chain { get; init; }

    [JsonPropertyName("cadence")]
    public required Cadence Cadence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("custom_interval_days")]
    public CustomIntervalDaysAlgoVoiGatewaySubscriptionsApi? CustomIntervalDays { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billing_anchor_day")]
    public BillingAnchorDayAlgoVoiGatewaySubscriptionsApi? BillingAnchorDay { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billing_timezone")]
    public string? BillingTimezone { get; init; } = "UTC";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cycle_anchor")]
    public CycleAnchor? CycleAnchor { get; init; } = CycleAnchor.Anniversary;

    /// <summary>
    /// First due date. Defaults to NOW() + cadence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("starts_at")]
    public StartsAt? StartsAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notify_channels")]
    public IReadOnlyList<string>? NotifyChannels { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notify_lead_hours")]
    [Minimum(1)]
    [Maximum(720)]
    public int? NotifyLeadHours { get; init; } = 72;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failed_payment_policy")]
    public FailedPaymentPolicySubscriptionCreate? FailedPaymentPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fx_lock_policy")]
    public FxLockPolicy? FxLockPolicy { get; init; } = FxLockPolicy.Send;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cancel_at_period_end")]
    public bool? CancelAtPeriodEnd { get; init; } = false;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("consent_terms_version")]
    public ConsentTermsVersion? ConsentTermsVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("consent_scope")]
    public IReadOnlyDictionary<string, JsonElement>? ConsentScope
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, JsonElement>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    public virtual bool Equals(SubscriptionCreate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomerId.ValueEquals(other.CustomerId)
            && Customer.ValueEquals(other.Customer)
            && Amount.ValueEquals(other.Amount)
            && Currency.ValueEquals(other.Currency)
            && Chain.ValueEquals(other.Chain)
            && Cadence.ValueEquals(other.Cadence)
            && CustomIntervalDays.ValueEquals(other.CustomIntervalDays)
            && BillingAnchorDay.ValueEquals(other.BillingAnchorDay)
            && BillingTimezone.ValueEquals(other.BillingTimezone)
            && CycleAnchor.ValueEquals(other.CycleAnchor)
            && StartsAt.ValueEquals(other.StartsAt)
            && NotifyChannels.ValueEquals(other.NotifyChannels)
            && NotifyLeadHours.ValueEquals(other.NotifyLeadHours)
            && FailedPaymentPolicy.ValueEquals(other.FailedPaymentPolicy)
            && FxLockPolicy.ValueEquals(other.FxLockPolicy)
            && CancelAtPeriodEnd.ValueEquals(other.CancelAtPeriodEnd)
            && ConsentTermsVersion.ValueEquals(other.ConsentTermsVersion)
            && ConsentScope.ValueEquals(other.ConsentScope)
            && Metadata.ValueEquals(other.Metadata);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomerId);
        hash.AddValue(Customer);
        hash.AddValue(Amount);
        hash.AddValue(Currency);
        hash.AddValue(Chain);
        hash.AddValue(Cadence);
        hash.AddValue(CustomIntervalDays);
        hash.AddValue(BillingAnchorDay);
        hash.AddValue(BillingTimezone);
        hash.AddValue(CycleAnchor);
        hash.AddValue(StartsAt);
        hash.AddValue(NotifyChannels);
        hash.AddValue(NotifyLeadHours);
        hash.AddValue(FailedPaymentPolicy);
        hash.AddValue(FxLockPolicy);
        hash.AddValue(CancelAtPeriodEnd);
        hash.AddValue(ConsentTermsVersion);
        hash.AddValue(ConsentScope);
        hash.AddValue(Metadata);

        return hash.ToHashCode();
    }
}
