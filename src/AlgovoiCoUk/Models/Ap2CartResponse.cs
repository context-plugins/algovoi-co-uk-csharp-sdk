using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Models.Enums;

namespace AlgovoiCoUk.Models;

public record Ap2CartResponse
{
    [JsonPropertyName("cart_id")]
    public required string CartId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("expires_at")]
    public required string ExpiresAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
