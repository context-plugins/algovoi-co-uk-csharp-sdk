using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(TenantIdAp2VerifyV1Ap2VerifyPostConverter))]
public record TenantIdAp2VerifyV1Ap2VerifyPost
{
    private readonly Optional<Guid> _guidValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TenantIdAp2VerifyV1Ap2VerifyPost(Optional<Guid> guidValue, Optional<UnknownArm> unknownValue)
    {
        _guidValue = guidValue;
        _unknownValue = unknownValue;
    }

    public static TenantIdAp2VerifyV1Ap2VerifyPost Guid(Guid value) => new(Optional<Guid>.Some(value), default);

    internal static TenantIdAp2VerifyV1Ap2VerifyPost Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetGuid(out Guid value) => _guidValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator TenantIdAp2VerifyV1Ap2VerifyPost(Guid value) => Guid(value);

    public TResult Match<TResult>(Func<Guid, TResult> onGuid, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGuid(out var guidValue) => onGuid(guidValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TenantIdAp2VerifyV1Ap2VerifyPost)} holds no value.")
        };

    public void Match(Action<Guid> onGuid, Action<JsonElement> otherwise)
    {
        if (TryGetGuid(out var guidValue)) onGuid(guidValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TenantIdAp2VerifyV1Ap2VerifyPost)} holds no value.");
    }

    public virtual bool Equals(TenantIdAp2VerifyV1Ap2VerifyPost? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetGuid(out var value) => other.TryGetGuid(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetGuid(out var guidValue))
        {
            hash.Add(0);
            hash.AddValue(guidValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TenantIdAp2VerifyV1Ap2VerifyPostConverter : JsonConverter<TenantIdAp2VerifyV1Ap2VerifyPost>
{
    public override TenantIdAp2VerifyV1Ap2VerifyPost Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Guid>(root, options, out var guidValue))
        {
            return TenantIdAp2VerifyV1Ap2VerifyPost.Guid(guidValue);
        }
        return TenantIdAp2VerifyV1Ap2VerifyPost.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        TenantIdAp2VerifyV1Ap2VerifyPost value,
        JsonSerializerOptions options)
    {
        if (value.TryGetGuid(out var guidValue))
        {
            JsonSerializer.Serialize(writer, guidValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(TenantIdAp2VerifyV1Ap2VerifyPost)} contains no valid value to serialize.");
        }
    }
}
