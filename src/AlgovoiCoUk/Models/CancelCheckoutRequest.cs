using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

/// <summary>
/// Body for POST /checkout/{token}/cancel (gateway-side).
/// <para>
/// F5 security fix: the cancel endpoint now requires cancel_secret so that
/// only the merchant (who received cancel_secret at link-creation time) can
/// cancel a link programmatically. Customers use the in-browser 'abandon'
/// flow which navigates them away without touching the backend.
/// </para>
/// </summary>
public record CancelCheckoutRequest
{
    [JsonPropertyName("cancel_secret")]
    [StringLength(128, MinimumLength = 1)]
    public required string CancelSecret
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
