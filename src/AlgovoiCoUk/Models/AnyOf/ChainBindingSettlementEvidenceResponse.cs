using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models.AnyOf;

[JsonConverter(typeof(ChainBindingSettlementEvidenceResponseConverter))]
public record ChainBindingSettlementEvidenceResponse
{
    private readonly Optional<ChainBinding> _chainBindingValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ChainBindingSettlementEvidenceResponse(Optional<ChainBinding> chainBindingValue,
        Optional<UnknownArm> unknownValue)
    {
        _chainBindingValue = chainBindingValue;
        _unknownValue = unknownValue;
    }

    public static ChainBindingSettlementEvidenceResponse ChainBinding(ChainBinding value) =>
        new(Optional<ChainBinding>.Some(value), default);

    internal static ChainBindingSettlementEvidenceResponse Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetChainBinding([NotNullWhen(true)] out ChainBinding? value) =>
        _chainBindingValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ChainBindingSettlementEvidenceResponse(ChainBinding value) => ChainBinding(value);

    public TResult Match<TResult>(Func<ChainBinding, TResult> onChainBinding, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetChainBinding(out var chainBindingValue) => onChainBinding(chainBindingValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(ChainBindingSettlementEvidenceResponse)} holds no value.")
        };

    public void Match(Action<ChainBinding> onChainBinding, Action<JsonElement> otherwise)
    {
        if (TryGetChainBinding(out var chainBindingValue)) onChainBinding(chainBindingValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ChainBindingSettlementEvidenceResponse)} holds no value.");
    }

    public virtual bool Equals(ChainBindingSettlementEvidenceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetChainBinding(out var value) => other.TryGetChainBinding(out var otherValue)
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

        if (TryGetChainBinding(out var chainBindingValue))
        {
            hash.Add(0);
            hash.AddValue(chainBindingValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ChainBindingSettlementEvidenceResponseConverter : JsonConverter<ChainBindingSettlementEvidenceResponse>
{
    public override ChainBindingSettlementEvidenceResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ChainBinding>(root, options, out var chainBindingValue))
        {
            return ChainBindingSettlementEvidenceResponse.ChainBinding(chainBindingValue);
        }
        return ChainBindingSettlementEvidenceResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ChainBindingSettlementEvidenceResponse value,
        JsonSerializerOptions options)
    {
        if (value.TryGetChainBinding(out var chainBindingValue))
        {
            JsonSerializer.Serialize(writer, chainBindingValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(ChainBindingSettlementEvidenceResponse)} contains no valid value to serialize.");
        }
    }
}
