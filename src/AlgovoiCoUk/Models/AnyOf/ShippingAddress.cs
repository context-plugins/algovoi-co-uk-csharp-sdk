using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(ShippingAddressConverter))]
public record ShippingAddress
{
    private readonly Optional<ContactAddress> _contactAddressValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ShippingAddress(Optional<ContactAddress> contactAddressValue, Optional<UnknownArm> unknownValue)
    {
        _contactAddressValue = contactAddressValue;
        _unknownValue = unknownValue;
    }

    public static ShippingAddress ContactAddress(ContactAddress value) =>
        new(Optional<ContactAddress>.Some(value), default);

    internal static ShippingAddress Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetContactAddress([NotNullWhen(true)] out ContactAddress? value) =>
        _contactAddressValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ShippingAddress(ContactAddress value) => ContactAddress(value);

    public TResult Match<TResult>(Func<ContactAddress, TResult> onContactAddress,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactAddress(out var contactAddressValue) => onContactAddress(contactAddressValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ShippingAddress)} holds no value.")
        };

    public void Match(Action<ContactAddress> onContactAddress, Action<JsonElement> otherwise)
    {
        if (TryGetContactAddress(out var contactAddressValue)) onContactAddress(contactAddressValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ShippingAddress)} holds no value.");
    }

    public virtual bool Equals(ShippingAddress? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetContactAddress(out var value) => other.TryGetContactAddress(out var otherValue)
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

        if (TryGetContactAddress(out var contactAddressValue))
        {
            hash.Add(0);
            hash.AddValue(contactAddressValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ShippingAddressConverter : JsonConverter<ShippingAddress>
{
    public override ShippingAddress Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ContactAddress>(root, options, out var contactAddressValue))
        {
            return ShippingAddress.ContactAddress(contactAddressValue);
        }
        return ShippingAddress.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ShippingAddress value, JsonSerializerOptions options)
    {
        if (value.TryGetContactAddress(out var contactAddressValue))
        {
            JsonSerializer.Serialize(writer, contactAddressValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ShippingAddress)} contains no valid value to serialize.");
        }
    }
}
