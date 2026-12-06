using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

public record ErrorGetProfile402
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("x402Version")]
    public int? X402Version { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accepts")]
    public IReadOnlyList<Accept>? Accepts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paidWith")]
    public IReadOnlyDictionary<string, JsonElement>? PaidWith
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ErrorGetProfile402? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return X402Version.ValueEquals(other.X402Version)
            && Accepts.ValueEquals(other.Accepts)
            && Error.ValueEquals(other.Error)
            && PaidWith.ValueEquals(other.PaidWith)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(X402Version);
        hash.AddValue(Accepts);
        hash.AddValue(Error);
        hash.AddValue(PaidWith);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
