using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

/// <summary>
/// Offline-verifiable chain evidence for a settled payment.
/// </summary>
public record ChainBinding
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheme")]
    public string? Scheme { get; init; } = "avm-proofpack/1";

    /// <summary>
    /// sha256 hex of the canonical bundle file bytes
    /// </summary>
    [JsonPropertyName("bundle_sha256")]
    public required string BundleSha256
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The avm-proofpack state-proof evidence bundle
    /// </summary>
    [JsonPropertyName("bundle")]
    public required IReadOnlyDictionary<string, JsonElement> Bundle
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ChainBinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Scheme.ValueEquals(other.Scheme)
            && BundleSha256.ValueEquals(other.BundleSha256)
            && Bundle.ValueEquals(other.Bundle)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Scheme);
        hash.AddValue(BundleSha256);
        hash.AddValue(Bundle);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
