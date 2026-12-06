using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record PayableReceiptVerifyRequest
{
    [JsonPropertyName("jws")]
    public required string Jws
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expected_payment_hash")]
    public ExpectedPaymentHash? ExpectedPaymentHash { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("receipt_required")]
    public bool? ReceiptRequired { get; init; } = false;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jwks")]
    public Jwks? Jwks { get; init; }
}
