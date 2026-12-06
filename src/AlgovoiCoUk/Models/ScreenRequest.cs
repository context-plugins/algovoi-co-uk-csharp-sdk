using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

public record ScreenRequest
{
    [JsonPropertyName("recipient_address")]
    [StringLength(128, MinimumLength = 4)]
    public required string RecipientAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("network")]
    [StringLength(64, MinimumLength = 4)]
    public required string Network
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amount_microunits")]
    public AmountMicrounits? AmountMicrounits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("asset")]
    public Asset? Asset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
