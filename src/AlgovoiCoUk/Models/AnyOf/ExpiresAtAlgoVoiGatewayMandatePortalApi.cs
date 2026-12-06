using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(ExpiresAtAlgoVoiGatewayMandatePortalApiConverter))]
public record ExpiresAtAlgoVoiGatewayMandatePortalApi
{
    private readonly Optional<DateTimeOffset> _dateTimeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ExpiresAtAlgoVoiGatewayMandatePortalApi(Optional<DateTimeOffset> dateTimeValue,
        Optional<UnknownArm> unknownValue)
    {
        _dateTimeValue = dateTimeValue;
        _unknownValue = unknownValue;
    }

    public static ExpiresAtAlgoVoiGatewayMandatePortalApi DateTime(DateTimeOffset value) =>
        new(Optional<DateTimeOffset>.Some(value), default);

    internal static ExpiresAtAlgoVoiGatewayMandatePortalApi Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetDateTime(out DateTimeOffset value) => _dateTimeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ExpiresAtAlgoVoiGatewayMandatePortalApi(DateTimeOffset value) => DateTime(value);

    public TResult Match<TResult>(Func<DateTimeOffset, TResult> onDateTime, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDateTime(out var dateTimeValue) => onDateTime(dateTimeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(ExpiresAtAlgoVoiGatewayMandatePortalApi)} holds no value.")
        };

    public void Match(Action<DateTimeOffset> onDateTime, Action<JsonElement> otherwise)
    {
        if (TryGetDateTime(out var dateTimeValue)) onDateTime(dateTimeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ExpiresAtAlgoVoiGatewayMandatePortalApi)} holds no value.");
    }

    public virtual bool Equals(ExpiresAtAlgoVoiGatewayMandatePortalApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetDateTime(out var value) => other.TryGetDateTime(out var otherValue)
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

        if (TryGetDateTime(out var dateTimeValue))
        {
            hash.Add(0);
            hash.AddValue(dateTimeValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ExpiresAtAlgoVoiGatewayMandatePortalApiConverter : JsonConverter<ExpiresAtAlgoVoiGatewayMandatePortalApi>
{
    public override ExpiresAtAlgoVoiGatewayMandatePortalApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<DateTimeOffset>(root, options, out var dateTimeValue))
        {
            return ExpiresAtAlgoVoiGatewayMandatePortalApi.DateTime(dateTimeValue);
        }
        return ExpiresAtAlgoVoiGatewayMandatePortalApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ExpiresAtAlgoVoiGatewayMandatePortalApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetDateTime(out var dateTimeValue))
        {
            JsonSerializer.Serialize(writer, dateTimeValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(ExpiresAtAlgoVoiGatewayMandatePortalApi)} contains no valid value to serialize.");
        }
    }
}
