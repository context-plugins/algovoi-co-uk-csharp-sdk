using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record MandatePortalResponse
{
    [JsonPropertyName("mandate_id")]
    public required Guid MandateId { get; init; }

    [JsonPropertyName("display_name")]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("balance_minor")]
    public required int BalanceMinor { get; init; }

    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("period")]
    public required string Period
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("period_cap_minor")]
    public required int PeriodCapMinor { get; init; }

    [JsonPropertyName("period_spent_minor")]
    public required int PeriodSpentMinor { get; init; }

    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("token")]
    public Token? Token { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("expires_at")]
    public required ExpiresAtAlgoVoiGatewayMandatePortalApi ExpiresAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("recent_charges")]
    public required IReadOnlyList<ChargeItemPublic> RecentCharges
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MandatePortalResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MandateId.ValueEquals(other.MandateId)
            && DisplayName.ValueEquals(other.DisplayName)
            && BalanceMinor.ValueEquals(other.BalanceMinor)
            && Currency.ValueEquals(other.Currency)
            && Period.ValueEquals(other.Period)
            && PeriodCapMinor.ValueEquals(other.PeriodCapMinor)
            && PeriodSpentMinor.ValueEquals(other.PeriodSpentMinor)
            && Status.ValueEquals(other.Status)
            && Token.ValueEquals(other.Token)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ExpiresAt.ValueEquals(other.ExpiresAt)
            && RecentCharges.ValueEquals(other.RecentCharges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MandateId);
        hash.AddValue(DisplayName);
        hash.AddValue(BalanceMinor);
        hash.AddValue(Currency);
        hash.AddValue(Period);
        hash.AddValue(PeriodCapMinor);
        hash.AddValue(PeriodSpentMinor);
        hash.AddValue(Status);
        hash.AddValue(Token);
        hash.AddValue(CreatedAt);
        hash.AddValue(ExpiresAt);
        hash.AddValue(RecentCharges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
