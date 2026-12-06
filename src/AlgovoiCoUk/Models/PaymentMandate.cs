using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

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
public record PaymentMandate
{
    /// <summary>
    /// The data contents of the payment mandate.
    /// </summary>
    [JsonPropertyName("payment_mandate_contents")]
    public required PaymentMandateContentsPaymentMandate PaymentMandateContents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Base64url-encoded SD-JWT-VC verifiable presentation binding the user's consent to the CartMandate + PaymentMandateContents hashes via a key-binding JWT's transaction_data claim.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user_authorization")]
    public UserAuthorization? UserAuthorization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
