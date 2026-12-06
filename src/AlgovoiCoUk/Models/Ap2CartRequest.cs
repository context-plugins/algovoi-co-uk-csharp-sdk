using System;
using System.Text.Json.Serialization;

namespace AlgovoiCoUk.Models;

/// <summary>
/// POST /ap2/cart — agent submits a merchant-signed CartMandate.
/// </summary>
public record Ap2CartRequest
{
    [JsonPropertyName("intent_id")]
    public required Guid IntentId { get; init; }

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
    [JsonPropertyName("mandate")]
    public required CartMandate Mandate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
