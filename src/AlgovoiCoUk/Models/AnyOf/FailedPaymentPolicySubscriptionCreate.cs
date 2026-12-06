using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(FailedPaymentPolicySubscriptionCreateConverter))]
public record FailedPaymentPolicySubscriptionCreate
{
    private readonly Optional<FailedPaymentPolicy> _failedPaymentPolicyValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private FailedPaymentPolicySubscriptionCreate(Optional<FailedPaymentPolicy> failedPaymentPolicyValue,
        Optional<UnknownArm> unknownValue)
    {
        _failedPaymentPolicyValue = failedPaymentPolicyValue;
        _unknownValue = unknownValue;
    }

    public static FailedPaymentPolicySubscriptionCreate FailedPaymentPolicy(FailedPaymentPolicy value) =>
        new(Optional<FailedPaymentPolicy>.Some(value), default);

    internal static FailedPaymentPolicySubscriptionCreate Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetFailedPaymentPolicy([NotNullWhen(true)] out FailedPaymentPolicy? value) =>
        _failedPaymentPolicyValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator FailedPaymentPolicySubscriptionCreate(FailedPaymentPolicy value) =>
        FailedPaymentPolicy(value);

    public TResult Match<TResult>(Func<FailedPaymentPolicy, TResult> onFailedPaymentPolicy,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFailedPaymentPolicy(out var failedPaymentPolicyValue) => onFailedPaymentPolicy(
                failedPaymentPolicyValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(FailedPaymentPolicySubscriptionCreate)} holds no value.")
        };

    public void Match(Action<FailedPaymentPolicy> onFailedPaymentPolicy, Action<JsonElement> otherwise)
    {
        if (TryGetFailedPaymentPolicy(out var failedPaymentPolicyValue)) onFailedPaymentPolicy(
            failedPaymentPolicyValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(FailedPaymentPolicySubscriptionCreate)} holds no value.");
    }

    public virtual bool Equals(FailedPaymentPolicySubscriptionCreate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetFailedPaymentPolicy(out var value) => other.TryGetFailedPaymentPolicy(out var otherValue)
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

        if (TryGetFailedPaymentPolicy(out var failedPaymentPolicyValue))
        {
            hash.Add(0);
            hash.AddValue(failedPaymentPolicyValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class FailedPaymentPolicySubscriptionCreateConverter : JsonConverter<FailedPaymentPolicySubscriptionCreate>
{
    public override FailedPaymentPolicySubscriptionCreate Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<FailedPaymentPolicy>(root, options, out var failedPaymentPolicyValue))
        {
            return FailedPaymentPolicySubscriptionCreate.FailedPaymentPolicy(failedPaymentPolicyValue);
        }
        return FailedPaymentPolicySubscriptionCreate.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        FailedPaymentPolicySubscriptionCreate value,
        JsonSerializerOptions options)
    {
        if (value.TryGetFailedPaymentPolicy(out var failedPaymentPolicyValue))
        {
            JsonSerializer.Serialize(writer, failedPaymentPolicyValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(FailedPaymentPolicySubscriptionCreate)} contains no valid value to serialize.");
        }
    }
}
