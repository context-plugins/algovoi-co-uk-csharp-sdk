using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;
using AlgovoiCoUk.Models.Enums;

namespace AlgovoiCoUk.Models;

public record ScreenResponse
{
    [JsonPropertyName("verdict")]
    public required Verdict Verdict
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sanctions_clear")]
    public required bool SanctionsClear { get; init; }

    [JsonPropertyName("recipient_kyb_status")]
    public required RecipientKybStatus RecipientKybStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("risk_tier")]
    public required RiskTier RiskTier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("reasons")]
    public required IReadOnlyList<string> Reasons
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("screened_at")]
    public required string ScreenedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("verdict_id")]
    public required string VerdictId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("network_normalised")]
    public required string NetworkNormalised
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tipping_off_notice")]
    public string? TippingOffNotice { get; init; } = "Reasons are intentionally generic. We do not disclose which sanctions list (if any) matched — SAMLA 2018 s.20.";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action_ref")]
    public ActionRef? ActionRef { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compliance_receipt")]
    public ComplianceReceipt? ComplianceReceipt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compliance_receipt_jws")]
    public ComplianceReceiptJws? ComplianceReceiptJws { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compliance_receipt_pef")]
    public ComplianceReceiptPef? ComplianceReceiptPef { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compliance_basis_ref")]
    public ComplianceBasisRef? ComplianceBasisRef { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compliance_basis_binding_ref")]
    public ComplianceBasisBindingRef? ComplianceBasisBindingRef { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compliance_basis_evidence")]
    public ComplianceBasisEvidence? ComplianceBasisEvidence { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request_signature_verified")]
    public RequestSignatureVerified? RequestSignatureVerified { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request_signature_keyid")]
    public RequestSignatureKeyid? RequestSignatureKeyid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request_signer_identity_anchored")]
    public RequestSignerIdentityAnchored? RequestSignerIdentityAnchored { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScreenResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Verdict.ValueEquals(other.Verdict)
            && SanctionsClear.ValueEquals(other.SanctionsClear)
            && RecipientKybStatus.ValueEquals(other.RecipientKybStatus)
            && RiskTier.ValueEquals(other.RiskTier)
            && Reasons.ValueEquals(other.Reasons)
            && ScreenedAt.ValueEquals(other.ScreenedAt)
            && VerdictId.ValueEquals(other.VerdictId)
            && NetworkNormalised.ValueEquals(other.NetworkNormalised)
            && TippingOffNotice.ValueEquals(other.TippingOffNotice)
            && ActionRef.ValueEquals(other.ActionRef)
            && ComplianceReceipt.ValueEquals(other.ComplianceReceipt)
            && ComplianceReceiptJws.ValueEquals(other.ComplianceReceiptJws)
            && ComplianceReceiptPef.ValueEquals(other.ComplianceReceiptPef)
            && ComplianceBasisRef.ValueEquals(other.ComplianceBasisRef)
            && ComplianceBasisBindingRef.ValueEquals(other.ComplianceBasisBindingRef)
            && ComplianceBasisEvidence.ValueEquals(other.ComplianceBasisEvidence)
            && RequestSignatureVerified.ValueEquals(other.RequestSignatureVerified)
            && RequestSignatureKeyid.ValueEquals(other.RequestSignatureKeyid)
            && RequestSignerIdentityAnchored.ValueEquals(other.RequestSignerIdentityAnchored)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Verdict);
        hash.AddValue(SanctionsClear);
        hash.AddValue(RecipientKybStatus);
        hash.AddValue(RiskTier);
        hash.AddValue(Reasons);
        hash.AddValue(ScreenedAt);
        hash.AddValue(VerdictId);
        hash.AddValue(NetworkNormalised);
        hash.AddValue(TippingOffNotice);
        hash.AddValue(ActionRef);
        hash.AddValue(ComplianceReceipt);
        hash.AddValue(ComplianceReceiptJws);
        hash.AddValue(ComplianceReceiptPef);
        hash.AddValue(ComplianceBasisRef);
        hash.AddValue(ComplianceBasisBindingRef);
        hash.AddValue(ComplianceBasisEvidence);
        hash.AddValue(RequestSignatureVerified);
        hash.AddValue(RequestSignatureKeyid);
        hash.AddValue(RequestSignerIdentityAnchored);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
