using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AlgovoiCoUk.Models;

public record VerifyRequest
{
    [JsonPropertyName("nonce")]
    [StringLength(64, MinimumLength = 8)]
    public required string Nonce
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("signature")]
    [StringLength(512, MinimumLength = 8)]
    public required string Signature
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
