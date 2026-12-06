using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record Ap2VerifyRequest
{
    [JsonPropertyName("mandate")]
    public required IReadOnlyDictionary<string, JsonElement> Mandate
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchant_id")]
    public MerchantId? MerchantId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tenant_id")]
    public TenantIdAlgovoiCoUkAp2Api? TenantId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Ap2VerifyRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mandate.ValueEquals(other.Mandate)
            && MerchantId.ValueEquals(other.MerchantId)
            && TenantId.ValueEquals(other.TenantId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mandate);
        hash.AddValue(MerchantId);
        hash.AddValue(TenantId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
