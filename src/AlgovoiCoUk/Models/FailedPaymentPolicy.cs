using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Core.Validation.Attributes;
using AlgovoiCoUk.Models.Enums;

namespace AlgovoiCoUk.Models;

public record FailedPaymentPolicy
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_retries")]
    [Minimum(0)]
    [Maximum(20)]
    public int? MaxRetries { get; init; } = 3;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intervals_hours")]
    public IReadOnlyList<int>? IntervalsHours { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("on_fail")]
    public OnFail? OnFail { get; init; } = OnFail.Cancel;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FailedPaymentPolicy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MaxRetries.ValueEquals(other.MaxRetries)
            && IntervalsHours.ValueEquals(other.IntervalsHours)
            && OnFail.ValueEquals(other.OnFail)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MaxRetries);
        hash.AddValue(IntervalsHours);
        hash.AddValue(OnFail);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
