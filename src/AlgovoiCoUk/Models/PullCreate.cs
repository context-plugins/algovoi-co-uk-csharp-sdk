using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Validation.Attributes;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// POST /v1/recurring/pulls request body — manual pull trigger.
/// </summary>
public record PullCreate
{
    [JsonPropertyName("authority_id")]
    public required Guid AuthorityId { get; init; }

    [JsonPropertyName("amount_minor")]
    [ExclusiveMinimum(0)]
    public required int AmountMinor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public Note? Note { get; init; }
}
