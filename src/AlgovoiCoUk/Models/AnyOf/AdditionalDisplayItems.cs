using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(AdditionalDisplayItemsConverter))]
public record AdditionalDisplayItems
{
    private readonly Optional<IReadOnlyList<PaymentItem>> _listOfPaymentItemValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private AdditionalDisplayItems(Optional<IReadOnlyList<PaymentItem>> listOfPaymentItemValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfPaymentItemValue = listOfPaymentItemValue;
        _unknownValue = unknownValue;
    }

    public static AdditionalDisplayItems ListOfPaymentItem(IReadOnlyList<PaymentItem> value) =>
        new(Optional<IReadOnlyList<PaymentItem>>.Some(value), default);

    internal static AdditionalDisplayItems Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfPaymentItem([NotNullWhen(true)] out IReadOnlyList<PaymentItem>? value) =>
        _listOfPaymentItemValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<PaymentItem>, TResult> onListOfPaymentItem,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfPaymentItem(out var listOfPaymentItemValue) => onListOfPaymentItem(
                listOfPaymentItemValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(AdditionalDisplayItems)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<PaymentItem>> onListOfPaymentItem, Action<JsonElement> otherwise)
    {
        if (TryGetListOfPaymentItem(out var listOfPaymentItemValue)) onListOfPaymentItem(listOfPaymentItemValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(AdditionalDisplayItems)} holds no value.");
    }

    public virtual bool Equals(AdditionalDisplayItems? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfPaymentItem(out var value) => other.TryGetListOfPaymentItem(out var otherValue)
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

        if (TryGetListOfPaymentItem(out var listOfPaymentItemValue))
        {
            hash.Add(0);
            hash.AddValue(listOfPaymentItemValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class AdditionalDisplayItemsConverter : JsonConverter<AdditionalDisplayItems>
{
    public override AdditionalDisplayItems Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<PaymentItem>>(root, options, out var listOfPaymentItemValue))
        {
            return AdditionalDisplayItems.ListOfPaymentItem(listOfPaymentItemValue);
        }
        return AdditionalDisplayItems.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, AdditionalDisplayItems value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfPaymentItem(out var listOfPaymentItemValue))
        {
            JsonSerializer.Serialize(writer, listOfPaymentItemValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(AdditionalDisplayItems)} contains no valid value to serialize.");
        }
    }
}
