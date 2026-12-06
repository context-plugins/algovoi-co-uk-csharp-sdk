using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record ChargeItemPublic
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("amount_minor")]
    public required int AmountMinor { get; init; }

    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("chain")]
    public required Chain Chain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("description")]
    public required DescriptionAlgoVoiGatewayMandatePortalApi Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("charged_at")]
    public required DateTimeOffset ChargedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
