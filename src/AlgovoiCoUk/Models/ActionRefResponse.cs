using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

public record ActionRefResponse
{
    [JsonPropertyName("action_ref")]
    public required string ActionRef
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("canonical_json")]
    public required string CanonicalJson
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sha256_hex")]
    public required string Sha256Hex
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

    [JsonPropertyName("canonicalization")]
    public required string Canonicalization
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("implementations_attested")]
    public required int ImplementationsAttested { get; init; }

    [JsonPropertyName("attestation_ref")]
    public required string AttestationRef
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
