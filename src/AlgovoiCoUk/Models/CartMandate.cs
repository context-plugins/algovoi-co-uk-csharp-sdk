using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// A cart whose contents have been digitally signed by the merchant.
/// <para>
/// merchant_authorization is a base64url-encoded JWT (typically RS256) with
/// claims: iss, sub, aud, iat, exp (5-15 min), jti, cart_hash. The cart_hash
/// is computed via RFC 8785 JCS over CartContents.
/// </para>
/// <para>
/// Spec source: ap2/types/mandate.py
/// </para>
/// </summary>
public record CartMandate
{
    /// <summary>
    /// The contents of the cart.
    /// </summary>
    [JsonPropertyName("contents")]
    public required CartContentsCartMandate Contents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A base64url-encoded JSON Web Token (JWT) that digitally signs the cart contents. Header: alg + kid. Payload: iss, sub, aud, iat, exp, jti, cart_hash (RFC 8785 JCS hash of CartContents).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchant_authorization")]
    public MerchantAuthorization? MerchantAuthorization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
