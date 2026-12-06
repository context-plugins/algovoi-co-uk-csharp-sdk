using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record TokenRequest
{
    /// <summary>
    /// Base64url ATB ZKP Phase 2 cert. Provide this OR federation_token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("atb_zk_credential")]
    public AtbZkCredential? AtbZkCredential { get; init; }

    /// <summary>
    /// Pre-composed federation token from algovoi-federation-validator. Provide this OR atb_zk_credential. Requires FEDERATION_VALIDATOR_ENABLED=true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("federation_token")]
    public FederationToken? FederationToken { get; init; }

    /// <summary>
    /// Per-session spend cap in USD. Defaults to 100.0. Set to 0 to allow dry-run session (no payments).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spend_cap_usd")]
    public SpendCapUsd? SpendCapUsd { get; init; }

    /// <summary>
    /// Session lifetime in seconds. Defaults to 3600. Max 86400 (24 h).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ttl_secs")]
    public TtlSecs? TtlSecs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
