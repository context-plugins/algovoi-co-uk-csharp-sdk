using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

public record MppChallengeResponse
{
    [JsonPropertyName("challenge")]
    public required IReadOnlyDictionary<string, JsonElement> Challenge
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonPropertyName("accepts")]
    public required IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> Accepts
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MppChallengeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Challenge.ValueEquals(other.Challenge)
            && Accepts.ValueEquals(other.Accepts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Challenge);
        hash.AddValue(Accepts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
