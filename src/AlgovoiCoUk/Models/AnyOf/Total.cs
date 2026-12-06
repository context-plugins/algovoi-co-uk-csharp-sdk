using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

/// <summary>
/// Overrides the original item total.
/// </summary>
[JsonConverter(typeof(TotalConverter))]
public record Total
{
    private readonly Optional<PaymentItem> _paymentItemValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Total(Optional<PaymentItem> paymentItemValue, Optional<UnknownArm> unknownValue)
    {
        _paymentItemValue = paymentItemValue;
        _unknownValue = unknownValue;
    }

    public static Total PaymentItem(PaymentItem value) => new(Optional<PaymentItem>.Some(value), default);

    internal static Total Unknown(JsonElement value) => new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetPaymentItem([NotNullWhen(true)] out PaymentItem? value) =>
        _paymentItemValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Total(PaymentItem value) => PaymentItem(value);

    public TResult Match<TResult>(Func<PaymentItem, TResult> onPaymentItem, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPaymentItem(out var paymentItemValue) => onPaymentItem(paymentItemValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Total)} holds no value.")
        };

    public void Match(Action<PaymentItem> onPaymentItem, Action<JsonElement> otherwise)
    {
        if (TryGetPaymentItem(out var paymentItemValue)) onPaymentItem(paymentItemValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Total)} holds no value.");
    }

    public virtual bool Equals(Total? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetPaymentItem(out var value) => other.TryGetPaymentItem(out var otherValue)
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

        if (TryGetPaymentItem(out var paymentItemValue))
        {
            hash.Add(0);
            hash.AddValue(paymentItemValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TotalConverter : JsonConverter<Total>
{
    public override Total Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<PaymentItem>(root, options, out var paymentItemValue))
        {
            return Total.PaymentItem(paymentItemValue);
        }
        return Total.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Total value, JsonSerializerOptions options)
    {
        if (value.TryGetPaymentItem(out var paymentItemValue))
        {
            JsonSerializer.Serialize(writer, paymentItemValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Total)} contains no valid value to serialize.");
        }
    }
}
