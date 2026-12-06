using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(BodyConverter))]
public record Body
{
    private readonly Optional<CancelSubscriptionBody> _cancelSubscriptionBodyValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Body(Optional<CancelSubscriptionBody> cancelSubscriptionBodyValue, Optional<UnknownArm> unknownValue)
    {
        _cancelSubscriptionBodyValue = cancelSubscriptionBodyValue;
        _unknownValue = unknownValue;
    }

    public static Body CancelSubscriptionBody(CancelSubscriptionBody value) =>
        new(Optional<CancelSubscriptionBody>.Some(value), default);

    internal static Body Unknown(JsonElement value) => new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCancelSubscriptionBody([NotNullWhen(true)] out CancelSubscriptionBody? value) =>
        _cancelSubscriptionBodyValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Body(CancelSubscriptionBody value) => CancelSubscriptionBody(value);

    public TResult Match<TResult>(Func<CancelSubscriptionBody, TResult> onCancelSubscriptionBody,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCancelSubscriptionBody(out var cancelSubscriptionBodyValue) => onCancelSubscriptionBody(
                cancelSubscriptionBodyValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Body)} holds no value.")
        };

    public void Match(Action<CancelSubscriptionBody> onCancelSubscriptionBody, Action<JsonElement> otherwise)
    {
        if (TryGetCancelSubscriptionBody(out var cancelSubscriptionBodyValue)) onCancelSubscriptionBody(
            cancelSubscriptionBodyValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Body)} holds no value.");
    }

    public virtual bool Equals(Body? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetCancelSubscriptionBody(out var value) => other.TryGetCancelSubscriptionBody(out var otherValue)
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

        if (TryGetCancelSubscriptionBody(out var cancelSubscriptionBodyValue))
        {
            hash.Add(0);
            hash.AddValue(cancelSubscriptionBodyValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class BodyConverter : JsonConverter<Body>
{
    public override Body Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<CancelSubscriptionBody>(root, options, out var cancelSubscriptionBodyValue))
        {
            return Body.CancelSubscriptionBody(cancelSubscriptionBodyValue);
        }
        return Body.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Body value, JsonSerializerOptions options)
    {
        if (value.TryGetCancelSubscriptionBody(out var cancelSubscriptionBodyValue))
        {
            JsonSerializer.Serialize(writer, cancelSubscriptionBodyValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Body)} contains no valid value to serialize.");
        }
    }
}
