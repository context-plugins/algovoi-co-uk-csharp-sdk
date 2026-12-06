using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(CustomerConverter))]
public record Customer
{
    private readonly Optional<CustomerRef> _customerRefValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Customer(Optional<CustomerRef> customerRefValue, Optional<UnknownArm> unknownValue)
    {
        _customerRefValue = customerRefValue;
        _unknownValue = unknownValue;
    }

    public static Customer CustomerRef(CustomerRef value) => new(Optional<CustomerRef>.Some(value), default);

    internal static Customer Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCustomerRef([NotNullWhen(true)] out CustomerRef? value) =>
        _customerRefValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Customer(CustomerRef value) => CustomerRef(value);

    public TResult Match<TResult>(Func<CustomerRef, TResult> onCustomerRef, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCustomerRef(out var customerRefValue) => onCustomerRef(customerRefValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Customer)} holds no value.")
        };

    public void Match(Action<CustomerRef> onCustomerRef, Action<JsonElement> otherwise)
    {
        if (TryGetCustomerRef(out var customerRefValue)) onCustomerRef(customerRefValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Customer)} holds no value.");
    }

    public virtual bool Equals(Customer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetCustomerRef(out var value) => other.TryGetCustomerRef(out var otherValue)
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

        if (TryGetCustomerRef(out var customerRefValue))
        {
            hash.Add(0);
            hash.AddValue(customerRefValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class CustomerConverter : JsonConverter<Customer>
{
    public override Customer Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<CustomerRef>(root, options, out var customerRefValue))
        {
            return Customer.CustomerRef(customerRefValue);
        }
        return Customer.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Customer value, JsonSerializerOptions options)
    {
        if (value.TryGetCustomerRef(out var customerRefValue))
        {
            JsonSerializer.Serialize(writer, customerRefValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Customer)} contains no valid value to serialize.");
        }
    }
}
