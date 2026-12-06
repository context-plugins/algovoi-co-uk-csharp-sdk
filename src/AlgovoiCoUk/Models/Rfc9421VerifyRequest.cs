using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

public record Rfc9421VerifyRequest
{
    /// <summary>
    /// HTTP method (e.g. POST)
    /// </summary>
    [JsonPropertyName("method")]
    public required string Method
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// HTTP authority (host[:port])
    /// </summary>
    [JsonPropertyName("authority")]
    public required string Authority
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Request path + query (e.g. /checkout?token=abc)
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// URI scheme
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheme")]
    public string? Scheme { get; init; } = "https";

    /// <summary>
    /// All HTTP headers as a flat dict (lowercase keys). Must include 'signature-input' and 'signature'. Include 'content-digest' when require_content_digest=true.
    /// </summary>
    [JsonPropertyName("headers")]
    public required IReadOnlyDictionary<string, string> Headers
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Request body, base64-encoded. Empty string for requests with no body.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("body_b64")]
    public string? BodyB64 { get; init; } = "";

    /// <summary>
    /// Ed25519 public key as 64-char hex (32 bytes). Must match the keyid used when signing.
    /// </summary>
    [JsonPropertyName("public_key_hex")]
    public required string PublicKeyHex
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If true, verify Content-Digest header against the body. Set false for GET/HEAD requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("require_content_digest")]
    public bool? RequireContentDigest { get; init; } = true;

    /// <summary>
    /// 'rfc9421' (default) for RFC 9421 §2.5 compliant signing base. 'algovoi-v0' for legacy format used in rfc9421_proxy_chain_v0 conformance vectors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public string? Mode { get; init; } = "rfc9421";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Rfc9421VerifyRequest? other)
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
            && Mode.ValueEquals(other.Mode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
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
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
