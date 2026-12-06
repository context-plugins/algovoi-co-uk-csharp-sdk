using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Cadence>))]
public sealed class Cadence : OpenStringEnum<Cadence>
{
    private Cadence(string value) : base(value)
    {
    }

    public static readonly Cadence Weekly = new("weekly");

    public static readonly Cadence Monthly = new("monthly");

    public static readonly Cadence Quarterly = new("quarterly");

    public static readonly Cadence Annual = new("annual");

    public static readonly Cadence Custom = new("custom");

    public TResult Match<TResult>(Func<TResult> onWeekly,
        Func<TResult> onMonthly,
        Func<TResult> onQuarterly,
        Func<TResult> onAnnual,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Weekly => onWeekly(),
            _ when this == Monthly => onMonthly(),
            _ when this == Quarterly => onQuarterly(),
            _ when this == Annual => onAnnual(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onWeekly,
        Action onMonthly,
        Action onQuarterly,
        Action onAnnual,
        Action onCustom,
        Action<string> otherwise)
    {
        if (this == Weekly) onWeekly();
        else if (this == Monthly) onMonthly();
        else if (this == Quarterly) onQuarterly();
        else if (this == Annual) onAnnual();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
