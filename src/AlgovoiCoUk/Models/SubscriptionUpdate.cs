using System.Text.Json.Serialization;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// PATCH-style partial update. Some fields (chain, currency, cadence) are
/// deliberately immutable post-creation — change those by cancelling and
/// creating a new subscription.
/// </summary>
public record SubscriptionUpdate
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notify_channels")]
    public NotifyChannels? NotifyChannels { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notify_lead_hours")]
    public NotifyLeadHours? NotifyLeadHours { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failed_payment_policy")]
    public FailedPaymentPolicySubscriptionCreate? FailedPaymentPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cancel_at_period_end")]
    public CancelAtPeriodEnd? CancelAtPeriodEnd { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public Metadata? Metadata { get; init; }
}
