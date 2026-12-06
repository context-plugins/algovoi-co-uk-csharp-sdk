using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// x402-style payment challenge returned to the agent.
/// <para>
/// For AlgoVoi crypto payments, this echoes the crypto extension data
/// (network, receiver, amount_microunits) so the agent can submit an
/// on-chain transaction. The cart_mandate_hash is the RFC 8785 JCS hash
/// of CartContents — the agent MUST include this in the tx note field
/// for on-chain anchoring (enforced by the facilitator verify step).
/// </para>
/// </summary>
public record Ap2PayResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payment_id")]
    public Guid? PaymentId { get; init; }

    [JsonPropertyName("network")]
    public required string Network
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("receiver")]
    public required string Receiver
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("amount_microunits")]
    public required int AmountMicrounits { get; init; }

    [JsonPropertyName("price_token")]
    public required string PriceToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("payment_reference")]
    public required string PaymentReference
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cart_mandate_hash")]
    public CartMandateHash? CartMandateHash { get; init; }
}
