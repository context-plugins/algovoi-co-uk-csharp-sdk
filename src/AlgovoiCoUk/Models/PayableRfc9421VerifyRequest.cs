using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;

namespace AlgovoiCoUk.Models;

public record PayableRfc9421VerifyRequest
{
    [JsonPropertyName("method")]
    public required string Method
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("authority")]
    public required string Authority
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("path")]
    public required string Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheme")]
    public string? Scheme { get; init; } = "https";

    [JsonPropertyName("headers")]
    public required IReadOnlyDictionary<string, string> Headers
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("body_b64")]
    public string? BodyB64 { get; init; } = "";

    [JsonPropertyName("public_key_hex")]
    public required string PublicKeyHex
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("require_content_digest")]
    public bool? RequireContentDigest { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public string? Mode { get; init; } = "rfc9421";

    public virtual bool Equals(PayableRfc9421VerifyRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Method.ValueEquals(other.Method)
            && Authority.ValueEquals(other.Authority)
            && Path.ValueEquals(other.Path)
            && Scheme.ValueEquals(other.Scheme)
            && Headers.ValueEquals(other.Headers)
            && BodyB64.ValueEquals(other.BodyB64)
            && PublicKeyHex.ValueEquals(other.PublicKeyHex)
            && RequireContentDigest.ValueEquals(other.RequireContentDigest)
            && Mode.ValueEquals(other.Mode);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Method);
        hash.AddValue(Authority);
        hash.AddValue(Path);
        hash.AddValue(Scheme);
        hash.AddValue(Headers);
        hash.AddValue(BodyB64);
        hash.AddValue(PublicKeyHex);
        hash.AddValue(RequireContentDigest);
        hash.AddValue(Mode);

        return hash.ToHashCode();
    }
}
