using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record Ap2PayRequestWithCart
{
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
    [JsonPropertyName("cart")]
    public required CartMandate Cart
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// User's instructions and authorization for payment.
    /// <para>
    /// user_authorization is a base64url-encoded SD-JWT-VC (Selective Disclosure
    /// Verifiable Credential) containing an issuer-signed JWT authorizing a 'cnf'
    /// claim and a key-binding JWT with transaction_data including the hashes of
    /// CartMandate and PaymentMandateContents (RFC 8785 JCS).
    /// </para>
    /// <para>
    /// Spec source: ap2/types/mandate.py
    /// </para>
    /// </summary>
    [JsonPropertyName("mandate")]
    public required PaymentMandate Mandate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("input")]
    public Input? Input { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("x_payment")]
    public XPayment? XPayment { get; init; }
}
