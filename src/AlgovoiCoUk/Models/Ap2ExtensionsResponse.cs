using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;

namespace AlgovoiCoUk.Models;

/// <summary>
/// GET /ap2/extensions — list of extensions this gateway supports.
/// </summary>
public record Ap2ExtensionsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ap2_version")]
    public string? Ap2Version { get; init; } = "0.1";

    [JsonPropertyName("extensions")]
    public required IReadOnlyList<Ap2ExtensionInfo> Extensions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(Ap2ExtensionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ap2Version.ValueEquals(other.Ap2Version)
            && Extensions.ValueEquals(other.Extensions);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ap2Version);
        hash.AddValue(Extensions);

        return hash.ToHashCode();
    }
}
