using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(ShippingOptionConverter))]
public record ShippingOption
{
    private readonly Optional<PaymentShippingOption> _paymentShippingOptionValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ShippingOption(Optional<PaymentShippingOption> paymentShippingOptionValue,
        Optional<UnknownArm> unknownValue)
    {
        _paymentShippingOptionValue = paymentShippingOptionValue;
        _unknownValue = unknownValue;
    }

    public static ShippingOption PaymentShippingOption(PaymentShippingOption value) =>
        new(Optional<PaymentShippingOption>.Some(value), default);

    internal static ShippingOption Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetPaymentShippingOption([NotNullWhen(true)] out PaymentShippingOption? value) =>
        _paymentShippingOptionValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ShippingOption(PaymentShippingOption value) => PaymentShippingOption(value);

    public TResult Match<TResult>(Func<PaymentShippingOption, TResult> onPaymentShippingOption,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPaymentShippingOption(out var paymentShippingOptionValue) => onPaymentShippingOption(
                paymentShippingOptionValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ShippingOption)} holds no value.")
        };

    public void Match(Action<PaymentShippingOption> onPaymentShippingOption, Action<JsonElement> otherwise)
    {
        if (TryGetPaymentShippingOption(out var paymentShippingOptionValue)) onPaymentShippingOption(
            paymentShippingOptionValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ShippingOption)} holds no value.");
    }

    public virtual bool Equals(ShippingOption? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetPaymentShippingOption(out var value) => other.TryGetPaymentShippingOption(out var otherValue)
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

        if (TryGetPaymentShippingOption(out var paymentShippingOptionValue))
        {
            hash.Add(0);
            hash.AddValue(paymentShippingOptionValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ShippingOptionConverter : JsonConverter<ShippingOption>
{
    public override ShippingOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<PaymentShippingOption>(root, options, out var paymentShippingOptionValue))
        {
            return ShippingOption.PaymentShippingOption(paymentShippingOptionValue);
        }
        return ShippingOption.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ShippingOption value, JsonSerializerOptions options)
    {
        if (value.TryGetPaymentShippingOption(out var paymentShippingOptionValue))
        {
            JsonSerializer.Serialize(writer, paymentShippingOptionValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ShippingOption)} contains no valid value to serialize.");
        }
    }
}
