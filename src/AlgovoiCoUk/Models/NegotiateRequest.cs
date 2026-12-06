using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record NegotiateRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("chains")]
    [MaxLength(64)]
    public IReadOnlyList<string>? Chains { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocols")]
    public Protocols? Protocols { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service_id")]
    public ServiceId? ServiceId { get; init; }

    public virtual bool Equals(NegotiateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Chains.ValueEquals(other.Chains)
            && Protocols.ValueEquals(other.Protocols)
            && ServiceId.ValueEquals(other.ServiceId);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Chains);
        hash.AddValue(Protocols);
        hash.AddValue(ServiceId);

        return hash.ToHashCode();
    }
}
