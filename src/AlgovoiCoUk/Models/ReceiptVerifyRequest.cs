using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// Request body for POST /v1/receipt/verify.
/// </summary>
public record ReceiptVerifyRequest
{
    /// <summary>
    /// Compact JWS string (header.payload.signature) as returned by /compliance/screen (compliance_receipt_jws field) or /verify (settlement_attestation_jws field).
    /// </summary>
    [JsonPropertyName("jws")]
    public required string Jws
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If supplied, the receipt's payment_hash field must equal this value. Use to bind a receipt to a specific transaction. Format: 'sha256:&lt;hex&gt;'.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expected_payment_hash")]
    public ExpectedPaymentHash? ExpectedPaymentHash { get; init; }

    /// <summary>
    /// If True, treat a missing JWS as a MISSING_ENVELOPE error rather than a format error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("receipt_required")]
    public bool? ReceiptRequired { get; init; } = false;

    /// <summary>
    /// Optional external JWKS dict ({'keys': [...]}) for verifying receipts signed by a third-party provider. If omitted, AlgoVoi's own platform key is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jwks")]
    public Jwks? Jwks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
