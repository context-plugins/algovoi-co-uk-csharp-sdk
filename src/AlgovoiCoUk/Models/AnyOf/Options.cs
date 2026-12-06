using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(OptionsConverter))]
public record Options
{
    private readonly Optional<PaymentOptions> _paymentOptionsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Options(Optional<PaymentOptions> paymentOptionsValue, Optional<UnknownArm> unknownValue)
    {
        _paymentOptionsValue = paymentOptionsValue;
        _unknownValue = unknownValue;
    }

    public static Options PaymentOptions(PaymentOptions value) => new(Optional<PaymentOptions>.Some(value), default);

    internal static Options Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetPaymentOptions([NotNullWhen(true)] out PaymentOptions? value) =>
        _paymentOptionsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Options(PaymentOptions value) => PaymentOptions(value);

    public TResult Match<TResult>(Func<PaymentOptions, TResult> onPaymentOptions,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPaymentOptions(out var paymentOptionsValue) => onPaymentOptions(paymentOptionsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Options)} holds no value.")
        };

    public void Match(Action<PaymentOptions> onPaymentOptions, Action<JsonElement> otherwise)
    {
        if (TryGetPaymentOptions(out var paymentOptionsValue)) onPaymentOptions(paymentOptionsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Options)} holds no value.");
    }

    public virtual bool Equals(Options? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetPaymentOptions(out var value) => other.TryGetPaymentOptions(out var otherValue)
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

        if (TryGetPaymentOptions(out var paymentOptionsValue))
        {
            hash.Add(0);
            hash.AddValue(paymentOptionsValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class OptionsConverter : JsonConverter<Options>
{
    public override Options Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<PaymentOptions>(root, options, out var paymentOptionsValue))
        {
            return Options.PaymentOptions(paymentOptionsValue);
        }
        return Options.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Options value, JsonSerializerOptions options)
    {
        if (value.TryGetPaymentOptions(out var paymentOptionsValue))
        {
            JsonSerializer.Serialize(writer, paymentOptionsValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Options)} contains no valid value to serialize.");
        }
    }
}
