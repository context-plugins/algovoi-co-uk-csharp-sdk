using System;
using System.Text.Json.Serialization;

namespace AlgovoiCoUk.Models;

/// <summary>
/// POST /ap2/pay — agent submits a PaymentMandate with user_authorization.
/// </summary>
public record Ap2PayRequest
{
    [JsonPropertyName("cart_id")]
    public required string CartId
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
}
