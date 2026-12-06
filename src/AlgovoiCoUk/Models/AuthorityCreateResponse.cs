using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// POST /v1/recurring/authorities response.
/// <para>
/// Wraps the server-recorded authority + the chain-specific payload the
/// customer's wallet signs to land the authorisation on-chain.
/// </para>
/// </summary>
public record AuthorityCreateResponse
{
    /// <summary>
    /// Standard authority response. Returned by GET / POST creates.
    /// </summary>
    [JsonPropertyName("authority")]
    public required AuthorityResponse Authority
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("customer_signing_payload")]
    public required IReadOnlyDictionary<string, JsonElement> CustomerSigningPayload
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorisation_url")]
    public AuthorisationUrl? AuthorisationUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthorityCreateResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Authority.ValueEquals(other.Authority)
            && CustomerSigningPayload.ValueEquals(other.CustomerSigningPayload)
            && AuthorisationUrl.ValueEquals(other.AuthorisationUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Authority);
        hash.AddValue(CustomerSigningPayload);
        hash.AddValue(AuthorisationUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
