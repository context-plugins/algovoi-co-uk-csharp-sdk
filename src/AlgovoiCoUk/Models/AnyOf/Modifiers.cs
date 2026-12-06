using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(ModifiersConverter))]
public record Modifiers
{
    private readonly Optional<IReadOnlyList<PaymentDetailsModifier>> _listOfPaymentDetailsModifierValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Modifiers(Optional<IReadOnlyList<PaymentDetailsModifier>> listOfPaymentDetailsModifierValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfPaymentDetailsModifierValue = listOfPaymentDetailsModifierValue;
        _unknownValue = unknownValue;
    }

    public static Modifiers ListOfPaymentDetailsModifier(IReadOnlyList<PaymentDetailsModifier> value) =>
        new(Optional<IReadOnlyList<PaymentDetailsModifier>>.Some(value), default);

    internal static Modifiers Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfPaymentDetailsModifier([NotNullWhen(true)] out IReadOnlyList<PaymentDetailsModifier>? value) =>
        _listOfPaymentDetailsModifierValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<PaymentDetailsModifier>, TResult> onListOfPaymentDetailsModifier,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfPaymentDetailsModifier(
                out var listOfPaymentDetailsModifierValue) => onListOfPaymentDetailsModifier(
                listOfPaymentDetailsModifierValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Modifiers)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<PaymentDetailsModifier>> onListOfPaymentDetailsModifier,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfPaymentDetailsModifier(
            out var listOfPaymentDetailsModifierValue)) onListOfPaymentDetailsModifier(
            listOfPaymentDetailsModifierValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Modifiers)} holds no value.");
    }

    public virtual bool Equals(Modifiers? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfPaymentDetailsModifier(out var value) => other.TryGetListOfPaymentDetailsModifier(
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

        if (TryGetListOfPaymentDetailsModifier(out var listOfPaymentDetailsModifierValue))
        {
            hash.Add(0);
            hash.AddValue(listOfPaymentDetailsModifierValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ModifiersConverter : JsonConverter<Modifiers>
{
    public override Modifiers Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<PaymentDetailsModifier>>(
            root,
            options,
            out var listOfPaymentDetailsModifierValue))
        {
            return Modifiers.ListOfPaymentDetailsModifier(listOfPaymentDetailsModifierValue);
        }
        return Modifiers.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Modifiers value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfPaymentDetailsModifier(out var listOfPaymentDetailsModifierValue))
        {
            JsonSerializer.Serialize(writer, listOfPaymentDetailsModifierValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Modifiers)} contains no valid value to serialize.");
        }
    }
}
