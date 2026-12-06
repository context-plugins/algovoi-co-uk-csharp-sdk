using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

public record Rfc9421VerifyResponse
{
    [JsonPropertyName("valid")]
    public required bool Valid { get; init; }

    [JsonPropertyName("signature_valid")]
    public required bool SignatureValid { get; init; }

    [JsonPropertyName("content_digest_valid")]
    public required bool ContentDigestValid { get; init; }

    [JsonPropertyName("signing_base")]
    public required string SigningBase
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("covered_components")]
    public required IReadOnlyList<string> CoveredComponents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("parameters")]
    public required IReadOnlyDictionary<string, JsonElement> Parameters
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonPropertyName("label")]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("errors")]
    public required IReadOnlyList<string> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("spec_ref")]
    public required string SpecRef
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("digest_spec_ref")]
    public required string DigestSpecRef
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Rfc9421VerifyResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Valid.ValueEquals(other.Valid)
            && SignatureValid.ValueEquals(other.SignatureValid)
            && ContentDigestValid.ValueEquals(other.ContentDigestValid)
            && SigningBase.ValueEquals(other.SigningBase)
            && CoveredComponents.ValueEquals(other.CoveredComponents)
            && Parameters.ValueEquals(other.Parameters)
            && Label.ValueEquals(other.Label)
            && Errors.ValueEquals(other.Errors)
            && SpecRef.ValueEquals(other.SpecRef)
            && DigestSpecRef.ValueEquals(other.DigestSpecRef)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Valid);
        hash.AddValue(SignatureValid);
        hash.AddValue(ContentDigestValid);
        hash.AddValue(SigningBase);
        hash.AddValue(CoveredComponents);
        hash.AddValue(Parameters);
        hash.AddValue(Label);
        hash.AddValue(Errors);
        hash.AddValue(SpecRef);
        hash.AddValue(DigestSpecRef);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
