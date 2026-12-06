using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AlgovoiCoUk.Models;

public record PayableUrlScreenRequest
{
    [JsonPropertyName("url")]
    [StringLength(2048, MinimumLength = 1)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("follow_redirects")]
    public bool? FollowRedirects { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("do_tls")]
    public bool? DoTls { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("do_rdap")]
    public bool? DoRdap { get; init; } = true;
}
