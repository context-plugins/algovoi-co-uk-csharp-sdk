using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record CustomerResponse
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("tenant_id")]
    public required Guid TenantId { get; init; }

    [JsonPropertyName("email")]
    public required Email Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("wallet_address")]
    public required WalletAddress WalletAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("metadata")]
    public required IReadOnlyDictionary<string, JsonElement> Metadata
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("deleted_at")]
    public required DeletedAt DeletedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomerResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && TenantId.ValueEquals(other.TenantId)
            && Email.ValueEquals(other.Email)
            && WalletAddress.ValueEquals(other.WalletAddress)
            && Metadata.ValueEquals(other.Metadata)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && DeletedAt.ValueEquals(other.DeletedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(TenantId);
        hash.AddValue(Email);
        hash.AddValue(WalletAddress);
        hash.AddValue(Metadata);
        hash.AddValue(CreatedAt);
        hash.AddValue(DeletedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
