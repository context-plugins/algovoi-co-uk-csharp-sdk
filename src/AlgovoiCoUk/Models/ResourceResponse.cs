using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record ResourceResponse
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("resource_id")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("networks")]
    public required IReadOnlyList<string> Networks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("amount_microunits")]
    public required int AmountMicrounits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("asset_id")]
    public AssetId? AssetId { get; init; }

    [JsonPropertyName("access_ttl_secs")]
    public required int AccessTtlSecs { get; init; }

    [JsonPropertyName("requirement_ttl_secs")]
    public required int RequirementTtlSecs { get; init; }

    [JsonPropertyName("note_binding_required")]
    public required bool NoteBindingRequired { get; init; }

    [JsonPropertyName("is_active")]
    public required bool IsActive { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_microalgos")]
    public int? PriceMicroalgos { get; init; } = 1000000;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payment_network")]
    public string? PaymentNetwork { get; init; } = "algorand_mainnet";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_fiat_cents")]
    public PriceFiatCents? PriceFiatCents { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_fiat_currency")]
    public PriceFiatCurrency? PriceFiatCurrency { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ResourceId.ValueEquals(other.ResourceId)
            && Networks.ValueEquals(other.Networks)
            && AmountMicrounits.ValueEquals(other.AmountMicrounits)
            && AssetId.ValueEquals(other.AssetId)
            && AccessTtlSecs.ValueEquals(other.AccessTtlSecs)
            && RequirementTtlSecs.ValueEquals(other.RequirementTtlSecs)
            && NoteBindingRequired.ValueEquals(other.NoteBindingRequired)
            && IsActive.ValueEquals(other.IsActive)
            && PriceMicroalgos.ValueEquals(other.PriceMicroalgos)
            && PaymentNetwork.ValueEquals(other.PaymentNetwork)
            && PriceFiatCents.ValueEquals(other.PriceFiatCents)
            && PriceFiatCurrency.ValueEquals(other.PriceFiatCurrency)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ResourceId);
        hash.AddValue(Networks);
        hash.AddValue(AmountMicrounits);
        hash.AddValue(AssetId);
        hash.AddValue(AccessTtlSecs);
        hash.AddValue(RequirementTtlSecs);
        hash.AddValue(NoteBindingRequired);
        hash.AddValue(IsActive);
        hash.AddValue(PriceMicroalgos);
        hash.AddValue(PaymentNetwork);
        hash.AddValue(PriceFiatCents);
        hash.AddValue(PriceFiatCurrency);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
