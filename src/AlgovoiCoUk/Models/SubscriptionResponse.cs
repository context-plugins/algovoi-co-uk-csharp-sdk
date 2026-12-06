using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;
using AlgovoiCoUk.Models.Enums;

namespace AlgovoiCoUk.Models;

public record SubscriptionResponse
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("tenant_id")]
    public required Guid TenantId { get; init; }

    [JsonPropertyName("customer_id")]
    public required Guid CustomerId { get; init; }

    [JsonPropertyName("amount_minor")]
    public required int AmountMinor { get; init; }

    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("chain")]
    public required string Chain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("receiver_address")]
    public required string ReceiverAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("cadence")]
    public required Cadence Cadence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("custom_interval_days")]
    public required CustomIntervalDays CustomIntervalDays
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("billing_anchor_day")]
    public required BillingAnchorDay BillingAnchorDay
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("billing_timezone")]
    public required string BillingTimezone
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("next_due_at")]
    public required DateTimeOffset NextDueAt { get; init; }

    [JsonPropertyName("cycle_anchor")]
    public required CycleAnchor CycleAnchor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required StatusSubscriptionResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("paused_at")]
    public required PausedAt PausedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("cancelled_at")]
    public required CancelledAt CancelledAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("cancel_at_period_end")]
    public required bool CancelAtPeriodEnd { get; init; }

    [JsonPropertyName("notify_channels")]
    public required IReadOnlyList<string> NotifyChannels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("notify_lead_hours")]
    public required int NotifyLeadHours { get; init; }

    [JsonPropertyName("failed_payment_policy")]
    public required IReadOnlyDictionary<string, JsonElement> FailedPaymentPolicy
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonPropertyName("fx_lock_policy")]
    public required FxLockPolicy FxLockPolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cancel_url")]
    public CancelUrl? CancelUrl { get; init; }

    [JsonPropertyName("metadata")]
    public required IReadOnlyDictionary<string, JsonElement> Metadata
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubscriptionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && TenantId.ValueEquals(other.TenantId)
            && CustomerId.ValueEquals(other.CustomerId)
            && AmountMinor.ValueEquals(other.AmountMinor)
            && Currency.ValueEquals(other.Currency)
            && Chain.ValueEquals(other.Chain)
            && ReceiverAddress.ValueEquals(other.ReceiverAddress)
            && Cadence.ValueEquals(other.Cadence)
            && CustomIntervalDays.ValueEquals(other.CustomIntervalDays)
            && BillingAnchorDay.ValueEquals(other.BillingAnchorDay)
            && BillingTimezone.ValueEquals(other.BillingTimezone)
            && NextDueAt.ValueEquals(other.NextDueAt)
            && CycleAnchor.ValueEquals(other.CycleAnchor)
            && Status.ValueEquals(other.Status)
            && PausedAt.ValueEquals(other.PausedAt)
            && CancelledAt.ValueEquals(other.CancelledAt)
            && CancelAtPeriodEnd.ValueEquals(other.CancelAtPeriodEnd)
            && NotifyChannels.ValueEquals(other.NotifyChannels)
            && NotifyLeadHours.ValueEquals(other.NotifyLeadHours)
            && FailedPaymentPolicy.ValueEquals(other.FailedPaymentPolicy)
            && FxLockPolicy.ValueEquals(other.FxLockPolicy)
            && CancelUrl.ValueEquals(other.CancelUrl)
            && Metadata.ValueEquals(other.Metadata)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(TenantId);
        hash.AddValue(CustomerId);
        hash.AddValue(AmountMinor);
        hash.AddValue(Currency);
        hash.AddValue(Chain);
        hash.AddValue(ReceiverAddress);
        hash.AddValue(Cadence);
        hash.AddValue(CustomIntervalDays);
        hash.AddValue(BillingAnchorDay);
        hash.AddValue(BillingTimezone);
        hash.AddValue(NextDueAt);
        hash.AddValue(CycleAnchor);
        hash.AddValue(Status);
        hash.AddValue(PausedAt);
        hash.AddValue(CancelledAt);
        hash.AddValue(CancelAtPeriodEnd);
        hash.AddValue(NotifyChannels);
        hash.AddValue(NotifyLeadHours);
        hash.AddValue(FailedPaymentPolicy);
        hash.AddValue(FxLockPolicy);
        hash.AddValue(CancelUrl);
        hash.AddValue(Metadata);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
