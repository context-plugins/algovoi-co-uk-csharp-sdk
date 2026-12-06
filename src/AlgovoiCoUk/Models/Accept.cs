using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

public record Accept
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheme")]
    public string? Scheme { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("network")]
    public string? Network { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("asset")]
    public string? Asset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payTo")]
    public string? PayTo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxAmountRequired")]
    public string? MaxAmountRequired { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxTimeoutSeconds")]
    public int? MaxTimeoutSeconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mimeType")]
    public string? MimeType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extra")]
    public IReadOnlyDictionary<string, JsonElement>? Extra
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Accept? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Scheme.ValueEquals(other.Scheme)
            && Network.ValueEquals(other.Network)
            && Asset.ValueEquals(other.Asset)
            && PayTo.ValueEquals(other.PayTo)
            && MaxAmountRequired.ValueEquals(other.MaxAmountRequired)
            && MaxTimeoutSeconds.ValueEquals(other.MaxTimeoutSeconds)
            && MimeType.ValueEquals(other.MimeType)
            && Extra.ValueEquals(other.Extra)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Scheme);
        hash.AddValue(Network);
        hash.AddValue(Asset);
        hash.AddValue(PayTo);
        hash.AddValue(MaxAmountRequired);
        hash.AddValue(MaxTimeoutSeconds);
        hash.AddValue(MimeType);
        hash.AddValue(Extra);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
