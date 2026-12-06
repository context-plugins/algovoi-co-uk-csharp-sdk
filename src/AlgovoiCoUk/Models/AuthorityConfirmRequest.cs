using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// POST /v1/recurring/authorities/{id}/confirm request body.
/// <para>
/// Submitted after the customer signs the on-chain authorisation. Carries
/// the on-chain identifier (e.g. ``app:12345`` for Algorand).
/// </para>
/// </summary>
public record AuthorityConfirmRequest
{
    [JsonPropertyName("on_chain_address")]
    [StringLength(128, MinimumLength = 1)]
    public required string OnChainAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("first_cycle_due_at")]
    public FirstCycleDueAt? FirstCycleDueAt { get; init; }
}
