using System.Text.Json.Serialization;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record Ap2ConfirmResponse
{
    [JsonPropertyName("verified")]
    public required bool Verified { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("access_token")]
    public AccessToken? AccessToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public Error? Error { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settlement_attestation")]
    public SettlementAttestation? SettlementAttestation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settlement_attestation_jws")]
    public SettlementAttestationJws? SettlementAttestationJws { get; init; }
}
