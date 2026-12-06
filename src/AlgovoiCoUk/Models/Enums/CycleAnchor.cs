using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CycleAnchor>))]
public sealed class CycleAnchor : OpenStringEnum<CycleAnchor>
{
    private CycleAnchor(string value) : base(value)
    {
    }

    public static readonly CycleAnchor Anniversary = new("anniversary");

    public static readonly CycleAnchor Calendar = new("calendar");

    public TResult Match<TResult>(Func<TResult> onAnniversary,
        Func<TResult> onCalendar,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Anniversary => onAnniversary(),
            _ when this == Calendar => onCalendar(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnniversary, Action onCalendar, Action<string> otherwise)
    {
        if (this == Anniversary) onAnniversary();
        else if (this == Calendar) onCalendar();
        else otherwise(Value);
    }
}
