using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RiskTier>))]
public sealed class RiskTier : OpenStringEnum<RiskTier>
{
    private RiskTier(string value) : base(value)
    {
    }

    public static readonly RiskTier Low = new("low");

    public static readonly RiskTier Medium = new("medium");

    public static readonly RiskTier High = new("high");

    public static readonly RiskTier Restricted = new("restricted");

    public static readonly RiskTier Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<TResult> onRestricted,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ when this == Restricted => onRestricted(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow,
        Action onMedium,
        Action onHigh,
        Action onRestricted,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else if (this == Restricted) onRestricted();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
