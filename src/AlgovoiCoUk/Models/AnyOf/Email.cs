using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Core.Validation;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(EmailConverter))]
public record Email
{
    private readonly Optional<string> _emailStringValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Email(Optional<string> emailStringValue, Optional<UnknownArm> unknownValue)
    {
        _emailStringValue = emailStringValue;
        _unknownValue = unknownValue;
    }

    public static Email EmailString(string value) => new(Optional<string>.Some(value), default);

    internal static Email Unknown(JsonElement value) => new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetEmailString([NotNullWhen(true)] out string? value) => _emailStringValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Email(string value) => EmailString(value);

    public TResult Match<TResult>(Func<string, TResult> onEmailString, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEmailString(out var emailStringValue) => onEmailString(emailStringValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Email)} holds no value.")
        };

    public void Match(Action<string> onEmailString, Action<JsonElement> otherwise)
    {
        if (TryGetEmailString(out var emailStringValue)) onEmailString(emailStringValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Email)} holds no value.");
    }

    public virtual bool Equals(Email? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetEmailString(out var value) => other.TryGetEmailString(out var otherValue)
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

        if (TryGetEmailString(out var emailStringValue))
        {
            hash.Add(0);
            hash.AddValue(emailStringValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class EmailConverter : JsonConverter<Email>
{
    public override Email Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            if (value.HasFormat(FormatKind.Email))
            {
                return Email.EmailString(value);
            }
        }
        return Email.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Email value, JsonSerializerOptions options)
    {
        if (value.TryGetEmailString(out var emailStringValue))
        {
            JsonSerializer.Serialize(writer, emailStringValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Email)} contains no valid value to serialize.");
        }
    }
}
