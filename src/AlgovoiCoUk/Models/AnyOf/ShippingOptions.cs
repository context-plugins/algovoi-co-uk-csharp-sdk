using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(ShippingOptionsConverter))]
public record ShippingOptions
{
    private readonly Optional<IReadOnlyList<PaymentShippingOption>> _listOfPaymentShippingOptionValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ShippingOptions(Optional<IReadOnlyList<PaymentShippingOption>> listOfPaymentShippingOptionValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfPaymentShippingOptionValue = listOfPaymentShippingOptionValue;
        _unknownValue = unknownValue;
    }

    public static ShippingOptions ListOfPaymentShippingOption(IReadOnlyList<PaymentShippingOption> value) =>
        new(Optional<IReadOnlyList<PaymentShippingOption>>.Some(value), default);

    internal static ShippingOptions Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfPaymentShippingOption([NotNullWhen(true)] out IReadOnlyList<PaymentShippingOption>? value) =>
        _listOfPaymentShippingOptionValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<PaymentShippingOption>, TResult> onListOfPaymentShippingOption,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfPaymentShippingOption(
                out var listOfPaymentShippingOptionValue) => onListOfPaymentShippingOption(
                listOfPaymentShippingOptionValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ShippingOptions)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<PaymentShippingOption>> onListOfPaymentShippingOption,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfPaymentShippingOption(out var listOfPaymentShippingOptionValue)) onListOfPaymentShippingOption(
            listOfPaymentShippingOptionValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ShippingOptions)} holds no value.");
    }

    public virtual bool Equals(ShippingOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfPaymentShippingOption(out var value) => other.TryGetListOfPaymentShippingOption(
                    out var otherValue)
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

        if (TryGetListOfPaymentShippingOption(out var listOfPaymentShippingOptionValue))
        {
            hash.Add(0);
            hash.AddValue(listOfPaymentShippingOptionValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ShippingOptionsConverter : JsonConverter<ShippingOptions>
{
    public override ShippingOptions Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<PaymentShippingOption>>(
            root,
            options,
            out var listOfPaymentShippingOptionValue))
        {
            return ShippingOptions.ListOfPaymentShippingOption(listOfPaymentShippingOptionValue);
        }
        return ShippingOptions.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ShippingOptions value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfPaymentShippingOption(out var listOfPaymentShippingOptionValue))
        {
            JsonSerializer.Serialize(writer, listOfPaymentShippingOptionValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ShippingOptions)} contains no valid value to serialize.");
        }
    }
}
